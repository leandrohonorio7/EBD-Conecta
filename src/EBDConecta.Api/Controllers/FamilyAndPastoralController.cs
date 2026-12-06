using System.Security.Claims;
using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record LinkFamilyRequest(Guid StudentId);
public sealed record FamilyChildResponse(Guid StudentId, string DisplayName, Guid ClassId, string ClassName);
public sealed record FamilyLessonResponse(Guid LessonId, string Title, DateOnly LessonDate, string BibleReference, string Summary, string PracticalChallenge);
public sealed record CreatePastoralFollowUpRequest(Guid StudentId, Guid ClassId, Guid? DoubtId, string? Notes);
public sealed record UpdatePastoralFollowUpRequest(PastoralFollowUpStatus Status, string? Notes, string? WhatsAppLink);
public sealed record PastoralFollowUpResponse(Guid Id, Guid StudentId, string StudentName, Guid ClassId, string ClassName, Guid? DoubtId, PastoralFollowUpStatus Status, string? Notes, string? WhatsAppLink, DateTimeOffset CreatedAt);
public sealed record PastoralAbsenceResponse(Guid StudentId, string StudentName, Guid ClassId, string ClassName, int ConsecutiveAbsences, DateTimeOffset LastRecordedAt);

[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class FamilyAndPastoralController(EBDConectaDbContext db) : ControllerBase
{
    [HttpPost("family/link")]
    [Authorize(Roles = "Admin,Superintendente,Teacher")]
    [ProducesResponseType(201)]
    public async Task<IActionResult> LinkFamily([FromHeader(Name = "X-Church-Id")]
        Guid churchId, [FromBody] LinkFamilyRequest request,
        CancellationToken cancellationToken)
    {
        var responsibleIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(responsibleIdValue, out var responsibleUserId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário responsável não identificado.");

        var student = await db.Students.SingleOrDefaultAsync(x => x.Id == request.StudentId && x.ChurchId == churchId && x.IsActive, cancellationToken);
        if (student is null)
            return Problem(statusCode: 404, title: "Aluno inexistente", detail: "Aluno não encontrado nesta igreja.");

        var existing = await db.FamilyMemberships
            .SingleOrDefaultAsync(x => x.ChurchId == churchId && x.ResponsibleUserId == responsibleUserId && x.StudentId == request.StudentId, cancellationToken);
        if (existing is null)
        {
            existing = new FamilyMembership(churchId, responsibleUserId, request.StudentId);
            db.FamilyMemberships.Add(existing);
        }
        existing.Activate();
        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(201, new { existing.Id, existing.Status });
    }

    [HttpGet("family/children")]
    public async Task<IActionResult> Children([FromHeader(Name = "X-Church-Id")]
        Guid churchId, CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(userIdValue, out var userId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário não identificado.");

        var children = await db.FamilyMemberships
            .Where(x => x.ChurchId == churchId && x.ResponsibleUserId == userId && x.Status == FamilyLinkStatus.Active)
            .Join(db.Students, link => link.StudentId, student => student.Id,
                (link, student) => new { link, student })
            .Join(db.ClassEnrollments, pair => pair.student.Id, enrollment => enrollment.StudentId,
                (pair, enrollment) => new { pair.student, enrollment })
            .Join(db.ChurchClasses, pair => pair.enrollment.ClassId, churchClass => churchClass.Id,
                (pair, churchClass) => new FamilyChildResponse(pair.student.Id, pair.student.DisplayName, churchClass.Id, churchClass.Name))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(children);
    }

    [HttpGet("family/lesson")]
    public async Task<IActionResult> FamilyLesson([FromHeader(Name = "X-Church-Id")]
        Guid churchId, CancellationToken cancellationToken)
    {
        var lesson = await db.Lessons
            .Where(x => x.ChurchId == churchId)
            .OrderByDescending(x => x.LessonDate)
            .Select(x => new FamilyLessonResponse(x.Id, x.Title, x.LessonDate, x.BibleReference, x.Summary, x.PracticalChallenge))
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        return lesson is null ? NotFound() : Ok(lesson);
    }

    [HttpGet("pastoral/absences")]
    [Authorize(Roles = "Admin,Superintendente,Teacher,Pastor")]
    public async Task<IActionResult> Absences([FromHeader(Name = "X-Church-Id")]
        Guid churchId, [FromQuery] int minimumAbsences = 2,
        CancellationToken cancellationToken = default)
    {
        var records = await db.Attendances
            .Where(x => x.ChurchId == churchId)
            .OrderByDescending(x => x.RecordedAt)
            .Select(x => new { x.StudentId, x.ClassId, x.Present, x.RecordedAt })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var result = new List<PastoralAbsenceResponse>();
        foreach (var studentId in records.Select(x => x.StudentId).Distinct())
        {
            var studentRecords = records.Where(x => x.StudentId == studentId).ToList();
            var consecutive = 0;
            foreach (var record in studentRecords.OrderByDescending(x => x.RecordedAt))
            {
                if (record.Present) break;
                consecutive++;
            }
            if (consecutive < minimumAbsences) continue;

            var latest = studentRecords.OrderByDescending(x => x.RecordedAt).First();
            var student = await db.Students.SingleAsync(x => x.Id == studentId, cancellationToken);
            var churchClass = await db.ChurchClasses.SingleAsync(x => x.Id == latest.ClassId, cancellationToken);
            result.Add(new PastoralAbsenceResponse(student.Id, student.DisplayName, latest.ClassId, churchClass.Name, consecutive, latest.RecordedAt));
        }

        return Ok(result.OrderByDescending(x => x.ConsecutiveAbsences));
    }

    [HttpGet("pastoral/follow-ups")]
    [Authorize(Roles = "Admin,Superintendente,Teacher,Pastor")]
    public async Task<IActionResult> FollowUps([FromHeader(Name = "X-Church-Id")]
        Guid churchId, CancellationToken cancellationToken)
    {
        var items = await db.PastoralFollowUps
            .Where(x => x.ChurchId == churchId)
            .Join(db.Students, followUp => followUp.StudentId, student => student.Id,
                (followUp, student) => new { followUp, student })
            .Join(db.ChurchClasses, pair => pair.followUp.ClassId, churchClass => churchClass.Id,
                (pair, churchClass) => new PastoralFollowUpResponse(pair.followUp.Id, pair.student.Id, pair.student.DisplayName,
                    churchClass.Id, churchClass.Name, pair.followUp.DoubtId, pair.followUp.Status,
                    pair.followUp.Notes, pair.followUp.WhatsAppLink, pair.followUp.CreatedAt))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(items.OrderByDescending(x => x.CreatedAt));
    }

    [HttpPost("pastoral/follow-ups")]
    [Authorize(Roles = "Admin,Superintendente,Teacher,Pastor")]
    [ProducesResponseType(201)]
    public async Task<IActionResult> CreateFollowUp([FromHeader(Name = "X-Church-Id")]
        Guid churchId, [FromBody] CreatePastoralFollowUpRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(userIdValue, out var ownerUserId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário responsável não identificado.");

        var studentExists = await db.Students.AnyAsync(x => x.Id == request.StudentId && x.ChurchId == churchId, cancellationToken);
        var classExists = await db.ChurchClasses.AnyAsync(x => x.Id == request.ClassId && x.ChurchId == churchId, cancellationToken);
        if (!studentExists || !classExists)
            return Problem(statusCode: 400, title: "Dados inválidos", detail: "Aluno ou turma não pertencem a esta igreja.");

        var existing = await db.PastoralFollowUps.SingleOrDefaultAsync(x =>
            x.ChurchId == churchId && x.StudentId == request.StudentId && x.DoubtId == request.DoubtId, cancellationToken);
        if (existing is not null)
            return Ok(existing);

        var followUp = new PastoralFollowUp(churchId, request.ClassId, request.StudentId, request.DoubtId, ownerUserId);
        followUp.UpdateStatus(PastoralFollowUpStatus.Open, request.Notes, null);
        db.PastoralFollowUps.Add(followUp);
        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(201, followUp);
    }

    [HttpPut("pastoral/follow-ups/{followUpId:guid}")]
    [Authorize(Roles = "Admin,Superintendente,Teacher,Pastor")]
    public async Task<IActionResult> UpdateFollowUp([FromHeader(Name = "X-Church-Id")]
        Guid churchId, Guid followUpId, [FromBody] UpdatePastoralFollowUpRequest request,
        CancellationToken cancellationToken)
    {
        var followUp = await db.PastoralFollowUps.SingleOrDefaultAsync(x => x.Id == followUpId && x.ChurchId == churchId, cancellationToken);
        if (followUp is null)
            return Problem(statusCode: 404, title: "Acompanhamento inexistente", detail: "Registro não encontrado nesta igreja.");

        followUp.UpdateStatus(request.Status, request.Notes, request.WhatsAppLink);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(followUp);
    }
}
