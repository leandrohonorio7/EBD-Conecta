using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record CreateStudentRequest(string DisplayName, Guid? UserId, bool IsVisitor = false, Guid? ClassId = null);
public sealed record UpdateStudentRequest(string DisplayName, bool IsVisitor);
public sealed record StudentResponse(Guid Id, string DisplayName, Guid? UserId, bool IsVisitor, bool IsActive);

[ApiController]
[Authorize]
[Route("api/v1/students")]
public sealed class StudentsController(EBDConectaDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<StudentResponse>>(200)]
    public async Task<IActionResult> List([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromQuery] Guid? classId,
        CancellationToken cancellationToken)
    {
        var query = db.Students.Where(x => x.ChurchId == churchId && x.IsActive);

        if (classId is Guid selectedClassId)
        {
            query = from student in query
                    join enrollment in db.ClassEnrollments
                        on student.Id equals enrollment.StudentId
                    where enrollment.ChurchId == churchId
                        && enrollment.ClassId == selectedClassId
                        && enrollment.IsActive
                    select student;
        }

        var students = await query
            .Select(x => new StudentResponse(x.Id, x.DisplayName, x.UserId, x.IsVisitor, x.IsActive))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(students);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Superintendente,Teacher")]
    [ProducesResponseType<StudentResponse>(201)]
    [ProducesResponseType<ProblemDetails>(400)]
    public async Task<IActionResult> Create([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] CreateStudentRequest request,
        CancellationToken cancellationToken)
    {
        if (churchId == Guid.Empty)
            return Problem(statusCode: 400, title: "Igreja ausente", detail: "Informe X-Church-Id.");
        if (string.IsNullOrWhiteSpace(request.DisplayName))
            return Problem(statusCode: 400, title: "Nome obrigatório", detail: "Informe o nome do aluno ou visitante.");

        if (request.ClassId is Guid classId)
        {
            var classExists = await db.ChurchClasses.AnyAsync(x => x.Id == classId && x.ChurchId == churchId && x.IsActive, cancellationToken);
            if (!classExists)
                return Problem(statusCode: 404, title: "Turma inexistente", detail: "Turma não encontrada nesta igreja.");
        }

        var student = new Student(churchId, request.DisplayName, request.UserId, request.IsVisitor);
        db.Students.Add(student);

        if (request.ClassId is Guid enrollmentClassId)
            db.ClassEnrollments.Add(new ClassEnrollment(churchId, enrollmentClassId, student.Id));

        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(201, new StudentResponse(student.Id, student.DisplayName, student.UserId, student.IsVisitor, student.IsActive));
    }

    [HttpPut("{studentId:guid}")]
    [Authorize(Roles = "Admin,Superintendente")]
    public async Task<IActionResult> Update([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid studentId, [FromBody] UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        var student = await db.Students.SingleOrDefaultAsync(
            x => x.Id == studentId && x.ChurchId == churchId,
            cancellationToken);
        if (student is null)
            return Problem(statusCode: 404, title: "Aluno inexistente", detail: "Aluno não encontrado nesta igreja.");
        student.UpdateDetails(request.DisplayName, request.IsVisitor);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new StudentResponse(student.Id, student.DisplayName, student.UserId, student.IsVisitor, student.IsActive));
    }

    [HttpDelete("{studentId:guid}")]
    [Authorize(Roles = "Admin,Superintendente")]
    public async Task<IActionResult> Deactivate([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid studentId, CancellationToken cancellationToken)
    {
        var student = await db.Students.SingleOrDefaultAsync(
            x => x.Id == studentId && x.ChurchId == churchId,
            cancellationToken);
        if (student is null)
            return Problem(statusCode: 404, title: "Aluno inexistente", detail: "Aluno não encontrado nesta igreja.");
        student.Deactivate();
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{studentId:guid}/classes/{classId:guid}")]
    [Authorize(Roles = "Admin,Superintendente")]
    public async Task<IActionResult> Unenroll([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid studentId, Guid classId, CancellationToken cancellationToken)
    {
        var enrollment = await db.ClassEnrollments.SingleOrDefaultAsync(
            x => x.ChurchId == churchId && x.StudentId == studentId && x.ClassId == classId,
            cancellationToken);
        if (enrollment is null)
            return Problem(statusCode: 404, title: "Matrícula inexistente", detail: "O aluno não está vinculado a esta turma.");
        enrollment.Deactivate();
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
