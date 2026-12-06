using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record AttendanceSyncItemRequest(
    Guid StudentId,
    bool Present,
    bool BroughtBible,
    bool IsVisitor,
    bool IsOnTime,
    bool BroughtMagazine,
    decimal? OfferingAmount,
    string ClientOperationId);

public sealed record AttendanceSyncRequest(Guid ClassId, Guid LessonId, IReadOnlyCollection<AttendanceSyncItemRequest> Items);
public sealed record AttendanceResponse(Guid Id, Guid StudentId, bool Present, bool BroughtBible, bool BroughtMagazine, bool IsVisitor, bool IsOnTime, decimal? OfferingAmount, DateTimeOffset RecordedAt);

[ApiController]
[Authorize]
[Route("api/v1/attendance")]
public sealed class AttendanceController(EBDConectaDbContext db) : ControllerBase
{
    [HttpPost("sync")]
    [Authorize(Roles = "Admin,Superintendente,Teacher")]
    [ProducesResponseType<IReadOnlyCollection<AttendanceResponse>>(200)]
    [ProducesResponseType<ProblemDetails>(400)]
    public async Task<IActionResult> Sync([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromHeader(Name = "X-Offline-Sync-Batch-Id")] string? batchId,
        [FromBody] AttendanceSyncRequest request,
        CancellationToken cancellationToken)
    {
        if (churchId == Guid.Empty || request.Items.Count == 0)
            return Problem(statusCode: 400, title: "Dados incompletos", detail: "Informe igreja, turma, lição e ao menos uma marcação.");

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var studentIds = request.Items.Select(x => x.StudentId).Distinct().ToArray();
        var validStudents = await db.Students
            .Where(x => x.ChurchId == churchId && studentIds.Contains(x.Id) && x.IsActive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (validStudents.Count != studentIds.Length)
            return Problem(statusCode: 400, title: "Aluno inválido", detail: "Um ou mais alunos não pertencem a esta igreja.");

        var responses = new List<AttendanceResponse>();

        foreach (var item in request.Items)
        {
            if (string.IsNullOrWhiteSpace(item.ClientOperationId))
                return Problem(statusCode: 400, title: "Idempotência obrigatória", detail: "Cada marcação deve possuir ClientOperationId.");

            var existing = await db.Attendances.SingleOrDefaultAsync(x =>
                x.ChurchId == churchId
                && x.ClientOperationId == item.ClientOperationId,
                cancellationToken);

            if (existing is not null)
            {
                responses.Add(new AttendanceResponse(existing.Id, existing.StudentId, existing.Present, existing.BroughtBible,
                    existing.BroughtMagazine, existing.IsVisitor, existing.IsOnTime, existing.OfferingAmount, existing.RecordedAt));
                continue;
            }

            var attendance = new Attendance(churchId, request.ClassId, request.LessonId, item.StudentId,
                item.Present, item.BroughtBible, item.IsVisitor, item.IsOnTime,
                string.IsNullOrWhiteSpace(batchId) ? AttendanceSource.Teacher : AttendanceSource.OfflineSync,
                item.ClientOperationId, item.BroughtMagazine, item.OfferingAmount);

            db.Attendances.Add(attendance);

            if (item.Present)
            {
                var idempotencyKey = $"attendance:{item.ClientOperationId}";
                var xpExists = await db.XpLedgers.AnyAsync(x => x.ChurchId == churchId && x.IdempotencyKey == idempotencyKey, cancellationToken);

                if (!xpExists)
                {
                    var points = 20 + (item.IsOnTime ? 10 : 0);
                    db.XpLedgers.Add(new XpLedger(churchId, item.StudentId, item.IsOnTime ? XpEventType.OnTimeAttendance : XpEventType.Attendance,
                        points, attendance.Id, idempotencyKey));

                    var balance = await db.StudentXpBalances.SingleOrDefaultAsync(x => x.ChurchId == churchId && x.StudentId == item.StudentId, cancellationToken);
                    if (balance is null)
                    {
                        balance = new StudentXpBalance(churchId, item.StudentId);
                        db.StudentXpBalances.Add(balance);
                    }
                    balance.Add(points);
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            responses.Add(new AttendanceResponse(attendance.Id, attendance.StudentId, attendance.Present, attendance.BroughtBible,
                item.BroughtMagazine, attendance.IsVisitor, attendance.IsOnTime, item.OfferingAmount, attendance.RecordedAt));
        }

        await transaction.CommitAsync(cancellationToken);
        return Ok(responses);
    }
}
