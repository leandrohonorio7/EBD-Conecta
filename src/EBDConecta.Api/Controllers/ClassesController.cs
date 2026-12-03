using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record CreateClassRequest(string Name, string? AgeRange, string? Theme);
public sealed record ClassResponse(Guid Id, string Name, string? AgeRange, string? Theme, bool IsActive);
public sealed record EnrollStudentRequest(Guid StudentId);

[ApiController]
[Authorize]
[Route("api/v1/classes")]
public sealed class ClassesController(EBDConectaDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<ClassResponse>>(200)]
    public async Task<IActionResult> List([FromHeader(Name = "X-Church-Id")] Guid churchId, CancellationToken cancellationToken)
    {
        var classes = await db.ChurchClasses
            .Where(x => x.ChurchId == churchId && x.IsActive)
            .Select(x => new ClassResponse(x.Id, x.Name, x.AgeRange, x.Theme, x.IsActive))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(classes);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType<ClassResponse>(201)]
    [ProducesResponseType<ProblemDetails>(400)]
    public async Task<IActionResult> Create([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] CreateClassRequest request,
        CancellationToken cancellationToken)
    {
        if (churchId == Guid.Empty)
            return Problem(statusCode: 400, title: "Igreja ausente", detail: "Informe X-Church-Id.");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Problem(statusCode: 400, title: "Nome obrigatório", detail: "Informe o nome da turma.");

        var exists = await db.ChurchClasses.AnyAsync(x => x.ChurchId == churchId && x.Name == request.Name.Trim(), cancellationToken);
        if (exists)
            return Problem(statusCode: 409, title: "Turma existente", detail: "Já existe uma turma com este nome nesta igreja.");

        var churchClass = new ChurchClass(churchId, request.Name, request.AgeRange, request.Theme);
        db.ChurchClasses.Add(churchClass);
        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(201, new ClassResponse(churchClass.Id, churchClass.Name, churchClass.AgeRange, churchClass.Theme, churchClass.IsActive));
    }

    [HttpPost("{classId:guid}/students")]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<IActionResult> Enroll([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid classId,
        [FromBody] EnrollStudentRequest request,
        CancellationToken cancellationToken)
    {
        var churchClass = await db.ChurchClasses.SingleOrDefaultAsync(x => x.Id == classId && x.ChurchId == churchId, cancellationToken);
        if (churchClass is null)
            return Problem(statusCode: 404, title: "Turma inexistente", detail: "Turma não encontrada nesta igreja.");

        var studentExists = await db.Students.AnyAsync(x => x.Id == request.StudentId && x.ChurchId == churchId, cancellationToken);
        if (!studentExists)
            return Problem(statusCode: 404, title: "Aluno inexistente", detail: "Aluno não encontrado nesta igreja.");

        var alreadyEnrolled = await db.ClassEnrollments.AnyAsync(x =>
            x.ChurchId == churchId && x.ClassId == classId && x.StudentId == request.StudentId,
            cancellationToken);

        if (!alreadyEnrolled)
        {
            db.ClassEnrollments.Add(new ClassEnrollment(churchId, classId, request.StudentId));
            await db.SaveChangesAsync(cancellationToken);
        }

        return NoContent();
    }
}
