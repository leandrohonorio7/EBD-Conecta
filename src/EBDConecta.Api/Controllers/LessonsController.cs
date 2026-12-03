using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record CreateLessonRequest(string Title, DateOnly LessonDate, string BibleReference, string Summary, string PracticalChallenge);
public sealed record LessonResponse(Guid Id, string Title, DateOnly LessonDate, string BibleReference, string Summary, string PracticalChallenge);
public sealed record CreatePillRequest(Guid? LessonId, string Title, string Content, DateOnly PublishDate);

[ApiController]
[Authorize]
[Route("api/v1/lessons")]
public sealed class LessonsController(EBDConectaDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<LessonResponse>>(200)]
    public async Task<IActionResult> List([FromHeader(Name = "X-Church-Id")] Guid churchId,
        CancellationToken cancellationToken)
    {
        var lessons = await db.Lessons
            .Where(x => x.ChurchId == churchId)
            .OrderByDescending(x => x.LessonDate)
            .Select(x => new LessonResponse(x.Id, x.Title, x.LessonDate, x.BibleReference, x.Summary, x.PracticalChallenge))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(lessons);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType<LessonResponse>(201)]
    public async Task<IActionResult> Create([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] CreateLessonRequest request,
        CancellationToken cancellationToken)
    {
        if (churchId == Guid.Empty || string.IsNullOrWhiteSpace(request.Title))
            return Problem(statusCode: 400, title: "Dados inválidos", detail: "Informe X-Church-Id e o título da lição.");

        var lesson = new Lesson(churchId, request.Title, request.LessonDate, request.BibleReference,
            request.Summary, request.PracticalChallenge);
        db.Lessons.Add(lesson);
        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(201, new LessonResponse(lesson.Id, lesson.Title, lesson.LessonDate,
            lesson.BibleReference, lesson.Summary, lesson.PracticalChallenge));
    }

    [HttpPost("{lessonId:guid}/pills")]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType(201)]
    public async Task<IActionResult> CreatePill([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid lessonId,
        [FromBody] CreatePillRequest request,
        CancellationToken cancellationToken)
    {
        var lessonExists = await db.Lessons.AnyAsync(x => x.Id == lessonId && x.ChurchId == churchId, cancellationToken);
        if (!lessonExists)
            return Problem(statusCode: 404, title: "Lição inexistente", detail: "Lição não encontrada nesta igreja.");

        var pill = new Pill(churchId, lessonId, request.Title, request.Content, request.PublishDate);
        db.Pills.Add(pill);
        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(201, pill);
    }
}
