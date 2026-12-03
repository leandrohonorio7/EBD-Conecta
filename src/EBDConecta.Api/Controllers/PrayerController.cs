using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record CreatePrayerRequest(Guid ClassId, PrayerKind Kind, string Text, bool IsAnonymous);
public sealed record PrayerResponse(Guid Id, Guid ClassId, PrayerKind Kind, string Text, bool IsAnonymous, DateTimeOffset CreatedAt);
public sealed record CreateDoubtRequest(Guid ClassId, Guid? LessonId, string Text, bool IsAnonymous);
public sealed record RespondDoubtRequest(string Response);

[ApiController]
[Authorize]
[Route("api/v1/prayers")]
public sealed class PrayerController(EBDConectaDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromQuery] Guid? classId,
        CancellationToken cancellationToken)
    {
        var query = db.PrayerPosts.Where(x => x.ChurchId == churchId);
        if (classId is Guid selectedClassId) query = query.Where(x => x.ClassId == selectedClassId);

        var posts = await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new PrayerResponse(x.Id, x.ClassId, x.Kind,
                x.IsAnonymous ? "Pedido anônimo" : x.Text, x.IsAnonymous, x.CreatedAt))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(posts);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] CreatePrayerRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(request.Text))
            return Problem(statusCode: 400, title: "Texto obrigatório", detail: "Informe o pedido ou gratidão.");

        var post = new PrayerPost(churchId, request.ClassId, userId, request.Kind, request.Text.Trim(), request.IsAnonymous);
        db.PrayerPosts.Add(post);
        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(201, new PrayerResponse(post.Id, post.ClassId, post.Kind,
            post.IsAnonymous ? "Pedido anônimo" : post.Text, post.IsAnonymous, post.CreatedAt));
    }

    [HttpPost("/api/v1/doubts")]
    public async Task<IActionResult> CreateDoubt([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] CreateDoubtRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(request.Text))
            return Problem(statusCode: 400, title: "Dúvida vazia", detail: "Digite a dúvida antes de enviar.");

        var doubt = new StudentDoubt(churchId, request.ClassId, request.LessonId, userId, request.Text.Trim(), request.IsAnonymous);
        db.StudentDoubts.Add(doubt);
        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(201, doubt);
    }

    [HttpPost("/api/v1/doubts/{doubtId:guid}/respond")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> RespondDoubt(Guid doubtId,
        [FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] RespondDoubtRequest request,
        CancellationToken cancellationToken)
    {
        var doubt = await db.StudentDoubts.SingleOrDefaultAsync(x => x.Id == doubtId && x.ChurchId == churchId, cancellationToken);
        if (doubt is null)
            return Problem(statusCode: 404, title: "Dúvida inexistente", detail: "Dúvida não encontrada nesta igreja.");

        doubt.Respond(request.Response);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(doubt);
    }

    private Guid GetUserId()
    {
        var value = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
    }
}
