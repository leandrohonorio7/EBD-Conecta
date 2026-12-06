using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record CreatePrayerRequest(Guid ClassId, PrayerKind Kind, string Text, bool IsAnonymous);
public sealed record PrayerAuthorResponse(string? Name, string? PhotoUrl);
public sealed record PrayerReactionSummary(int LikeCount, int PrayingCount, PrayerReactionType? CurrentUserReaction);
public sealed record PrayerResponse(Guid Id, Guid ClassId, PrayerKind Kind, string Text, bool IsAnonymous, DateTimeOffset CreatedAt, PrayerAuthorResponse Author, PrayerReactionSummary Reactions);
public sealed record PrayerReactionParticipantResponse(Guid UserId, string DisplayName, string? PhotoUrl, PrayerReactionType Type, DateTimeOffset CreatedAt);
public sealed record PrayerReactionRequest(PrayerReactionType Type);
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

        var userIdValue = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        Guid.TryParse(userIdValue, out var userId);

        var posts = await query
            .OrderByDescending(x => x.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var postIds = posts.Select(x => x.Id).ToArray();
        var reactions = await db.PrayerReactions
            .Where(x => postIds.Contains(x.PostId))
            .ToListAsync(cancellationToken);
        var authorIds = posts.Where(x => !x.IsAnonymous).Select(x => x.UserId).Distinct().ToArray();
        var authors = await db.Users
            .Where(x => authorIds.Contains(x.Id))
            .Select(x => new { x.Id, x.DisplayName, x.PhotoUrl })
            .ToListAsync(cancellationToken);

        var response = posts.Select(post =>
        {
            var postReactions = reactions.Where(x => x.PostId == post.Id).ToList();
            var author = post.IsAnonymous ? null : authors.SingleOrDefault(x => x.Id == post.UserId);
            var current = postReactions.SingleOrDefault(x => x.UserId == userId)?.Type;
            return new PrayerResponse(
                post.Id,
                post.ClassId,
                post.Kind,
                post.IsAnonymous ? (post.Kind == PrayerKind.Prayer ? "Pedido anônimo" : "Gratidão anônima") : post.Text,
                post.IsAnonymous,
                post.CreatedAt,
                new PrayerAuthorResponse(author?.DisplayName, author?.PhotoUrl),
                new PrayerReactionSummary(
                    postReactions.Count(x => x.Type == PrayerReactionType.Like),
                    postReactions.Count(x => x.Type == PrayerReactionType.Praying),
                    current));
        }).ToList();

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] CreatePrayerRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(request.Text))
            return Problem(statusCode: 400, title: "Texto obrigatório", detail: "Informe o pedido ou gratidão.");
        if (!Enum.IsDefined(request.Kind))
            return Problem(statusCode: 400, title: "Tipo inválido", detail: "Use Pedido ou Gratidão.");

        var classExists = await db.ChurchClasses
            .AsNoTracking()
            .AnyAsync(x => x.Id == request.ClassId && x.ChurchId == churchId && x.IsActive, cancellationToken);
        if (!classExists)
            return Problem(statusCode: 404, title: "Turma inexistente", detail: "A turma não foi encontrada nesta igreja.");

        var post = new PrayerPost(churchId, request.ClassId, userId, request.Kind, request.Text.Trim(), request.IsAnonymous);
        db.PrayerPosts.Add(post);
        await db.SaveChangesAsync(cancellationToken);

        var author = post.IsAnonymous ? null : await db.Users.SingleOrDefaultAsync(x => x.Id == userId, cancellationToken);
        return StatusCode(201, new PrayerResponse(post.Id, post.ClassId, post.Kind,
            post.IsAnonymous ? (post.Kind == PrayerKind.Prayer ? "Pedido anônimo" : "Gratidão anônima") : post.Text,
            post.IsAnonymous, post.CreatedAt,
            new PrayerAuthorResponse(author?.DisplayName, author?.PhotoUrl),
            new PrayerReactionSummary(0, 0, null)));
    }

    [HttpPut("{postId:guid}/reaction")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> SetReaction(Guid postId,
        [FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] PrayerReactionRequest request,
        CancellationToken cancellationToken)
    {
        var post = await db.PrayerPosts.SingleOrDefaultAsync(x => x.Id == postId && x.ChurchId == churchId, cancellationToken);
        if (post is null)
            return Problem(statusCode: 404, title: "Mensagem inexistente", detail: "A mensagem não foi encontrada nesta igreja.");
        if (!Enum.IsDefined(request.Type))
            return Problem(statusCode: 400, title: "Reação inválida", detail: "Use Curtir ou Em oração.");

        var userIdValue = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdValue, out var userId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário não identificado.");

        var reaction = await db.PrayerReactions.SingleOrDefaultAsync(x => x.PostId == postId && x.UserId == userId, cancellationToken);
        if (reaction is null)
        {
            reaction = new PrayerReaction(postId, userId, request.Type);
            db.PrayerReactions.Add(reaction);
        }
        else
        {
            reaction.ChangeType(request.Type);
        }

        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { postId, type = request.Type });
    }

    [HttpDelete("{postId:guid}/reaction")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> RemoveReaction(Guid postId,
        [FromHeader(Name = "X-Church-Id")] Guid churchId,
        CancellationToken cancellationToken)
    {
        var postExists = await db.PrayerPosts.AnyAsync(x => x.Id == postId && x.ChurchId == churchId, cancellationToken);
        if (!postExists)
            return Problem(statusCode: 404, title: "Mensagem inexistente", detail: "A mensagem não foi encontrada nesta igreja.");

        var userIdValue = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdValue, out var userId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário não identificado.");

        var reaction = await db.PrayerReactions.SingleOrDefaultAsync(x => x.PostId == postId && x.UserId == userId, cancellationToken);
        if (reaction is not null)
        {
            db.PrayerReactions.Remove(reaction);
            await db.SaveChangesAsync(cancellationToken);
        }
        return NoContent();
    }

    [HttpGet("{postId:guid}/reactions")]
    public async Task<IActionResult> ListReactions(Guid postId,
        [FromHeader(Name = "X-Church-Id")] Guid churchId,
        CancellationToken cancellationToken)
    {
        var post = await db.PrayerPosts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == postId && x.ChurchId == churchId, cancellationToken);
        if (post is null)
            return Problem(statusCode: 404, title: "Mensagem inexistente", detail: "A mensagem não foi encontrada nesta igreja.");

        if (post.IsAnonymous)
            return Ok(Array.Empty<PrayerReactionParticipantResponse>());

        var reactions = await db.PrayerReactions
            .Where(x => x.PostId == postId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new { x.UserId, x.Type, x.CreatedAt })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (reactions.Count == 0)
            return Ok(Array.Empty<PrayerReactionParticipantResponse>());

        var userIds = reactions.Select(x => x.UserId).Distinct().ToArray();
        var users = await db.Users
            .Where(x => userIds.Contains(x.Id) && x.IsActive)
            .Select(x => new { x.Id, x.DisplayName, x.PhotoUrl })
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var usersById = users.ToDictionary(x => x.Id);

        var participants = reactions
            .Where(reaction => usersById.ContainsKey(reaction.UserId))
            .Select(reaction =>
            {
                var user = usersById[reaction.UserId];
                return new PrayerReactionParticipantResponse(
                    user.Id,
                    user.DisplayName,
                    user.PhotoUrl,
                    reaction.Type,
                    reaction.CreatedAt);
            })
            .ToList();

        return Ok(participants);
    }

    [HttpDelete("{postId:guid}")]
    [Authorize(Roles = "Admin,Superintendente")]
    public async Task<IActionResult> DeletePost(Guid postId,
        [FromHeader(Name = "X-Church-Id")] Guid churchId,
        CancellationToken cancellationToken)
    {
        var post = await db.PrayerPosts.SingleOrDefaultAsync(
            x => x.Id == postId && x.ChurchId == churchId,
            cancellationToken);
        if (post is null)
            return Problem(statusCode: 404, title: "Mensagem inexistente", detail: "Mensagem não encontrada nesta igreja.");
        var reactions = await db.PrayerReactions
            .Where(x => x.PostId == postId)
            .ToListAsync(cancellationToken);
        db.PrayerReactions.RemoveRange(reactions);
        db.PrayerPosts.Remove(post);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("/api/v1/doubts")]
    [Authorize(Roles = "Admin,Superintendente,Teacher")]
    public async Task<IActionResult> ListDoubts([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromQuery] Guid? classId,
        CancellationToken cancellationToken)
    {
        var query = db.StudentDoubts.Where(x => x.ChurchId == churchId);
        if (classId is Guid selectedClassId)
            query = query.Where(x => x.ClassId == selectedClassId);

        var doubts = await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new
            {
                x.Id,
                x.ClassId,
                x.LessonId,
                x.Text,
                x.IsAnonymous,
                x.TeacherResponse,
                x.AnsweredAt,
                x.CreatedAt
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(doubts);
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
    [Authorize(Roles = "Admin,Superintendente,Teacher")]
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
