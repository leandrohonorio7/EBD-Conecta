using EBDConecta.Api.Auth;
using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record AdminChurchRequest(string Name, string Slug, string InviteCode);
public sealed record AdminUserResponse(Guid Id, string DisplayName, string Email, string Role, bool IsActive, string? ClassId, string? ClassName);
public sealed record UpdateUserRoleRequest(MembershipRole Role);
public sealed record UpdateUserStatusRequest(bool IsActive);
public sealed record AdminCreateUserRequest(string DisplayName, string Email, string Password, MembershipRole Role);

[ApiController]
[Authorize(Roles = "Admin,Superintendente")]
[Route("api/v1/admin")]
public sealed class AdminController(
    EBDConectaDbContext db,
    PasswordHasher passwordHasher) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard([FromHeader(Name = "X-Church-Id")] Guid churchId,
        CancellationToken cancellationToken)
    {
        var dashboard = new
        {
            classes = await db.ChurchClasses.CountAsync(x => x.ChurchId == churchId && x.IsActive, cancellationToken),
            students = await db.Students.CountAsync(x => x.ChurchId == churchId && x.IsActive, cancellationToken),
            users = await db.ChurchMemberships.CountAsync(x => x.ChurchId == churchId && x.IsActive, cancellationToken),
            lessons = await db.Lessons.CountAsync(x => x.ChurchId == churchId, cancellationToken),
            quizzes = await db.Quizzes.CountAsync(x => x.ChurchId == churchId && x.IsActive, cancellationToken),
            prayerPosts = await db.PrayerPosts.CountAsync(x => x.ChurchId == churchId, cancellationToken),
            rewards = await db.Rewards.CountAsync(x => x.ChurchId == churchId && x.IsActive, cancellationToken),
            pastoralFollowUps = await db.PastoralFollowUps.CountAsync(x => x.ChurchId == churchId, cancellationToken)
        };
        return Ok(dashboard);
    }

    [HttpGet("church")]
    public async Task<IActionResult> GetChurch([FromHeader(Name = "X-Church-Id")] Guid churchId,
        CancellationToken cancellationToken)
    {
        var church = await db.Churches.AsNoTracking().SingleOrDefaultAsync(
            x => x.Id == churchId && x.IsActive,
            cancellationToken);
        return church is null
            ? Problem(statusCode: 404, title: "Igreja inexistente", detail: "Igreja não encontrada.")
            : Ok(new { church.Id, church.Name, church.Slug, church.InviteCode, church.PrimaryColor, church.LogoUrl });
    }

    [HttpPut("church")]
    public async Task<IActionResult> UpdateChurch([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] AdminChurchRequest request, CancellationToken cancellationToken)
    {
        var church = await db.Churches.SingleOrDefaultAsync(
            x => x.Id == churchId && x.IsActive,
            cancellationToken);
        if (church is null)
            return Problem(statusCode: 404, title: "Igreja inexistente", detail: "Igreja não encontrada.");
        try
        {
            church.UpdateDetails(request.Name, request.Slug, request.InviteCode);
            await db.SaveChangesAsync(cancellationToken);
            return Ok(new { church.Id, church.Name, church.Slug, church.InviteCode });
        }
        catch (ArgumentException failure)
        {
            return Problem(statusCode: 422, title: "Dados inválidos", detail: failure.Message);
        }
    }

    [HttpGet("users")]
    public async Task<IActionResult> Users([FromHeader(Name = "X-Church-Id")] Guid churchId,
        CancellationToken cancellationToken)
    {
        var memberships = await db.ChurchMemberships
            .Where(x => x.ChurchId == churchId)
            .Join(db.Users,
                membership => membership.UserId,
                user => user.Id,
                (membership, user) => new { membership, user })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var studentIds = memberships.Select(x => x.user.Id).ToArray();
        var students = await db.Students
            .Where(x => x.ChurchId == churchId && x.UserId != null && studentIds.Contains(x.UserId.Value))
            .Select(x => new { x.UserId, x.Id })
            .ToListAsync(cancellationToken);

        var enrollmentByStudent = await db.ClassEnrollments
            .Where(x => x.ChurchId == churchId && x.IsActive)
            .Join(db.ChurchClasses,
                enrollment => enrollment.ClassId,
                churchClass => churchClass.Id,
                (enrollment, churchClass) => new { enrollment.StudentId, churchClass.Id, churchClass.Name })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var result = memberships.Select(item =>
        {
            var student = students.SingleOrDefault(x => x.UserId == item.user.Id);
            var enrollment = student is null
                ? null
                : enrollmentByStudent.SingleOrDefault(x => x.StudentId == student.Id);
            return new AdminUserResponse(
                item.user.Id,
                item.user.DisplayName,
                item.user.Email,
                item.membership.Role.ToString(),
                item.membership.IsActive,
                enrollment?.Id.ToString(),
                enrollment?.Name);
        }).ToList();

        return Ok(result);
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] AdminCreateUserRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName) || string.IsNullOrWhiteSpace(request.Email))
            return Problem(statusCode: 422, title: "Dados inválidos", detail: "Informe nome e email.");
        if (request.Password.Length < 10)
            return Problem(statusCode: 422, title: "Senha inválida", detail: "Use pelo menos 10 caracteres.");
        if (request.Role is MembershipRole.Admin or MembershipRole.Superintendente)
        {
            var hasSuperintendent = await db.ChurchMemberships.AnyAsync(
                x => x.ChurchId == churchId && x.Role == MembershipRole.Superintendente && x.IsActive,
                cancellationToken);
            if (!hasSuperintendent && request.Role == MembershipRole.Admin)
                return Problem(statusCode: 409, title: "Superintendência necessária", detail: "O Superintendente deve existir antes de criar outros administradores.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email, cancellationToken))
            return Problem(statusCode: 409, title: "Usuário existente", detail: "Já existe uma conta com este email.");

        var user = new User(request.DisplayName.Trim(), email, passwordHasher.Hash(request.Password));
        db.Users.Add(user);
        db.ChurchMemberships.Add(new ChurchMembership(churchId, user.Id, request.Role));
        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(201, new AdminUserResponse(user.Id, user.DisplayName, user.Email, request.Role.ToString(), true, null, null));
    }

    [HttpPut("users/{userId:guid}/role")]
    public async Task<IActionResult> UpdateRole([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid userId, [FromBody] UpdateUserRoleRequest request, CancellationToken cancellationToken)
    {
        var membership = await db.ChurchMemberships.SingleOrDefaultAsync(
            x => x.ChurchId == churchId && x.UserId == userId,
            cancellationToken);
        if (membership is null)
            return Problem(statusCode: 404, title: "Usuário inexistente", detail: "Usuário não encontrado nesta igreja.");
        membership.UpdateRole(request.Role);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { userId, role = request.Role.ToString() });
    }

    [HttpPut("users/{userId:guid}/status")]
    public async Task<IActionResult> UpdateStatus([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid userId, [FromBody] UpdateUserStatusRequest request, CancellationToken cancellationToken)
    {
        var membership = await db.ChurchMemberships.SingleOrDefaultAsync(
            x => x.ChurchId == churchId && x.UserId == userId,
            cancellationToken);
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (membership is null || user is null)
            return Problem(statusCode: 404, title: "Usuário inexistente", detail: "Usuário não encontrado nesta igreja.");
        if (request.IsActive)
        {
            membership.Activate();
            user.Activate();
        }
        else
        {
            membership.Deactivate();
            user.Deactivate();
        }
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { userId, isActive = request.IsActive });
    }
}
