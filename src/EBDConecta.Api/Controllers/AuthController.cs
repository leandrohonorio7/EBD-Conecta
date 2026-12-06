using EBDConecta.Api.Auth;
using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EBDConecta.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    EBDConectaDbContext db,
    PasswordHasher passwordHasher,
    TokenService tokenService,
    ILogger<AuthController> logger) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType<AuthResponse>(201)]
    [ProducesResponseType<ProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var displayName = request.DisplayName?.Trim();
        var email = request.Email?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(displayName) || displayName.Length > 160)
            return Problem(statusCode: 400, title: "Nome inválido", detail: "Informe um nome entre 1 e 160 caracteres.");
        if (string.IsNullOrWhiteSpace(email) || email.Length > 320 || !email.Contains('@'))
            return Problem(statusCode: 400, title: "Email inválido", detail: "Informe um email válido.");
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 10)
            return Problem(statusCode: 400, title: "Senha fraca", detail: "A senha deve possuir pelo menos 10 caracteres.");

        if (await db.Users.AnyAsync(x => x.Email == email, cancellationToken))
            return Problem(statusCode: 409, title: "Usuário existente", detail: "Já existe uma conta com este email.");

        Church? church = null;
        if (request.ChurchId is Guid churchId)
            church = await db.Churches.SingleOrDefaultAsync(x => x.Id == churchId && x.IsActive, cancellationToken);
        else if (!string.IsNullOrWhiteSpace(request.ChurchInviteCode))
            church = await db.Churches.SingleOrDefaultAsync(x => x.InviteCode == request.ChurchInviteCode.Trim().ToUpperInvariant() && x.IsActive, cancellationToken);

        if (church is null)
            return Problem(statusCode: 400, title: "Igreja não encontrada", detail: "Informe um código de convite ou igreja válido.");

        if (!Enum.TryParse<MembershipRole>(request.Role, ignoreCase: true, out var role)
            || role is MembershipRole.Admin or MembershipRole.Superintendente or MembershipRole.Teacher or MembershipRole.Pastor)
            role = MembershipRole.Student;

        var user = new User(displayName, email, passwordHasher.Hash(request.Password));
        var membership = new ChurchMembership(church.Id, user.Id, role);

        db.Users.Add(user);
        db.ChurchMemberships.Add(membership);
        await db.SaveChangesAsync(cancellationToken);

        var refreshToken = tokenService.Create(user, [membership]).RefreshToken;
        await SaveRefreshTokenAsync(user, refreshToken, cancellationToken);

        var (accessToken, newRefreshToken) = tokenService.Create(user, [membership]);
        var me = await BuildMeAsync(user, cancellationToken);

        logger.LogInformation("User {UserId} registered for church {ChurchId}", user.Id, church.Id);
        return StatusCode(201, new AuthResponse(accessToken, newRefreshToken, me));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(200)]
    [ProducesResponseType<ProblemDetails>(401)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email?.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email && x.IsActive, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            return Problem(statusCode: 401, title: "Credenciais inválidas", detail: "Email ou senha incorretos.");

        var memberships = await db.ChurchMemberships
            .Where(x => x.UserId == user.Id && x.IsActive)
            .ToListAsync(cancellationToken);

        if (memberships.Count == 0)
            return Problem(statusCode: 403, title: "Sem associação", detail: "O usuário não possui acesso a nenhuma igreja.");

        var (accessToken, refreshToken) = tokenService.Create(user, memberships);
        await SaveRefreshTokenAsync(user, refreshToken, cancellationToken);

        var me = await BuildMeAsync(user, cancellationToken);
        logger.LogInformation("User {UserId} logged in", user.Id);
        return Ok(new AuthResponse(accessToken, refreshToken, me));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType<AuthResponse>(200)]
    [ProducesResponseType<ProblemDetails>(401)]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Problem(statusCode: 400, title: "Refresh token ausente", detail: "Informe o refresh token.");

        var tokenHash = TokenService.HashRefreshToken(request.RefreshToken);
        var stored = await db.RefreshTokens
            .SingleOrDefaultAsync(x => x.TokenHash == tokenHash && x.RevokedAt == null && x.ExpiresAt > DateTimeOffset.UtcNow, cancellationToken);

        if (stored is null)
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Refresh token expirado ou revogado.");

        stored.Revoke();
        var user = await db.Users.SingleAsync(x => x.Id == stored.UserId && x.IsActive, cancellationToken);
        var memberships = await db.ChurchMemberships.Where(x => x.UserId == user.Id && x.IsActive).ToListAsync(cancellationToken);

        var (accessToken, refreshToken) = tokenService.Create(user, memberships);
        await SaveRefreshTokenAsync(user, refreshToken, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new AuthResponse(accessToken, refreshToken, await BuildMeAsync(user, cancellationToken)));
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var hash = TokenService.HashRefreshToken(request.RefreshToken);
            var tokens = await db.RefreshTokens.Where(x => x.TokenHash == hash).ToListAsync(cancellationToken);
            foreach (var token in tokens) token.Revoke();
            await db.SaveChangesAsync(cancellationToken);
        }

        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<MeResponse>(200)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário não identificado no token.");

        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == userId && x.IsActive, cancellationToken);
        if (user is null) return Problem(statusCode: 401, title: "Usuário inexistente", detail: "Sessão não corresponde a um usuário ativo.");

        return Ok(await BuildMeAsync(user, cancellationToken));
    }

    private async Task SaveRefreshTokenAsync(User user, string refreshToken, CancellationToken cancellationToken)
    {
        var stored = new RefreshToken(
            user.Id,
            TokenService.HashRefreshToken(refreshToken),
            Guid.NewGuid().ToString("N"),
            DateTimeOffset.UtcNow.AddDays(30));

        db.RefreshTokens.Add(stored);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<MeResponse> BuildMeAsync(User user, CancellationToken cancellationToken)
    {
        var memberships = await db.ChurchMemberships
            .Where(x => x.UserId == user.Id && x.IsActive)
            .Join(db.Churches,
                membership => membership.ChurchId,
                church => church.Id,
                (membership, church) => new { membership, church })
            .ToListAsync(cancellationToken);

        var students = await db.Students
            .Where(x => x.UserId == user.Id && x.IsActive)
            .Select(x => new { x.Id, x.ChurchId })
            .ToListAsync(cancellationToken);

        var studentChurchIds = students.Select(x => x.ChurchId).ToHashSet();
        var studentIds = students.Select(x => x.Id).ToArray();
        var enrollments = await db.ClassEnrollments
            .Where(x => x.IsActive && studentChurchIds.Contains(x.ChurchId) && studentIds.Contains(x.StudentId))
            .Join(db.ChurchClasses,
                enrollment => enrollment.ClassId,
                churchClass => churchClass.Id,
                (enrollment, churchClass) => new
                {
                    enrollment.ChurchId,
                    enrollment.StudentId,
                    churchClass.Id,
                    churchClass.Name
                })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var enrollmentByChurch = new Dictionary<Guid, (Guid Id, string Name)>();
        foreach (var enrollment in enrollments)
        {
            enrollmentByChurch.TryAdd(enrollment.ChurchId, (enrollment.Id, enrollment.Name));
        }

        var responses = memberships.Select(item =>
        {
            var hasEnrollment = enrollmentByChurch.TryGetValue(item.church.Id, out var enrollment);
            return new MembershipResponse(
                item.church.Id,
                item.church.Name,
                item.membership.Role.ToString(),
                hasEnrollment ? enrollment.Id.ToString() : null,
                hasEnrollment ? enrollment.Name : null);
        }).ToList();

        return new MeResponse(user.Id, user.DisplayName, user.Email, user.PhotoUrl, responses);
    }
}
