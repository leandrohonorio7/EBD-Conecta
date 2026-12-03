using System.Security.Claims;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

[ApiController]
[Route("api/v1/profile")]
public sealed class ProfileController(
    EBDConectaDbContext db,
    IConfiguration configuration) : ControllerBase
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    [Authorize]
    [HttpPost("photo")]
    [RequestSizeLimit(2 * 1024 * 1024)]
    [ProducesResponseType(200)]
    [ProducesResponseType<ProblemDetails>(400)]
    public async Task<IActionResult> UploadPhoto(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0 || file.Length > 2 * 1024 * 1024)
            return Problem(statusCode: 400, title: "Foto inválida", detail: "Selecione uma imagem de até 2 MB.");
        if (!AllowedContentTypes.Contains(file.ContentType))
            return Problem(statusCode: 400, title: "Formato inválido", detail: "Use JPEG, PNG ou WebP.");

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(userIdValue, out var userId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário não identificado.");

        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == userId && x.IsActive, cancellationToken);
        if (user is null)
            return Problem(statusCode: 401, title: "Usuário inexistente", detail: "Sessão não corresponde a um usuário ativo.");

        var extension = file.ContentType switch
        {
            "image/jpeg" => "jpg",
            "image/png" => "png",
            _ => "webp"
        };
        var root = configuration["ProfilePhotos:RootPath"]
            ?? (Environment.OSVersion.Platform is PlatformID.Win32NT
                ? Path.Combine(AppContext.BaseDirectory, "storage", "profile-photos")
                : "/app/storage/profile-photos");
        Directory.CreateDirectory(root);

        var fileName = $"{userId}.{extension}";
        var filePath = Path.Combine(root, fileName);
        await using (var stream = System.IO.File.Create(filePath))
            await file.CopyToAsync(stream, cancellationToken);

        foreach (var oldExtension in new[] { "jpg", "png", "webp" })
        {
            if (oldExtension != extension)
            {
                var oldPath = Path.Combine(root, $"{userId}.{oldExtension}");
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
            }
        }

        var photoUrl = $"/api/v1/profile/photo/{userId}?v={DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        user.SetPhotoUrl(photoUrl);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { photoUrl });
    }

    [Authorize]
    [HttpDelete("photo")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> RemovePhoto(CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(userIdValue, out var userId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário não identificado.");

        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == userId && x.IsActive, cancellationToken);
        if (user is null)
            return Problem(statusCode: 401, title: "Usuário inexistente", detail: "Sessão não corresponde a um usuário ativo.");

        var root = configuration["ProfilePhotos:RootPath"]
            ?? (Environment.OSVersion.Platform is PlatformID.Win32NT
                ? Path.Combine(AppContext.BaseDirectory, "storage", "profile-photos")
                : "/app/storage/profile-photos");
        foreach (var extension in new[] { "jpg", "png", "webp" })
        {
            var filePath = Path.Combine(root, $"{userId}.{extension}");
            if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
        }

        user.SetPhotoUrl(null);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("photo/{userId:guid}")]
    public async Task<IActionResult> GetPhoto(Guid userId, CancellationToken cancellationToken)
    {
        var root = configuration["ProfilePhotos:RootPath"]
            ?? (Environment.OSVersion.Platform is PlatformID.Win32NT
                ? Path.Combine(AppContext.BaseDirectory, "storage", "profile-photos")
                : "/app/storage/profile-photos");

        foreach (var extension in new[] { "jpg", "png", "webp" })
        {
            var filePath = Path.Combine(root, $"{userId}.{extension}");
            if (!System.IO.File.Exists(filePath)) continue;
            var contentType = extension switch
            {
                "jpg" => "image/jpeg",
                "png" => "image/png",
                _ => "image/webp"
            };
            Response.Headers.CacheControl = "public, max-age=86400";
            return PhysicalFile(filePath, contentType);
        }

        return NotFound();
    }
}
