using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Controllers;

public sealed record CreateRewardRequest(string Name, string? Description, int XpCost, int Stock);
public sealed record UpdateRewardRequest(string Name, string? Description, int XpCost, int Stock);
public sealed record RewardResponse(Guid Id, string Name, string? Description, int XpCost, int Stock, bool IsActive);
public sealed record RedeemRewardRequest(Guid RewardId);

[ApiController]
[Authorize]
[Route("api/v1/rewards")]
public sealed class RewardsController(EBDConectaDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<RewardResponse>>(200)]
    public async Task<IActionResult> List([FromHeader(Name = "X-Church-Id")] Guid churchId,
        CancellationToken cancellationToken)
    {
        var rewards = await db.Rewards
            .Where(x => x.ChurchId == churchId && x.IsActive && x.Stock > 0)
            .Select(x => new RewardResponse(x.Id, x.Name, x.Description, x.XpCost, x.Stock, x.IsActive))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(rewards);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Superintendente")]
    [ProducesResponseType<RewardResponse>(201)]
    [ProducesResponseType<ProblemDetails>(400)]
    public async Task<IActionResult> Create([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] CreateRewardRequest request,
        CancellationToken cancellationToken)
    {
        if (churchId == Guid.Empty || string.IsNullOrWhiteSpace(request.Name) || request.XpCost < 1 || request.Stock < 0)
            return Problem(statusCode: 400, title: "Dados inválidos", detail: "Informe nome, custo XP positivo e estoque válido.");

        var reward = new Reward(churchId, request.Name.Trim(), request.Description?.Trim(), request.XpCost, request.Stock);
        db.Rewards.Add(reward);
        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(201, new RewardResponse(reward.Id, reward.Name, reward.Description, reward.XpCost, reward.Stock, reward.IsActive));
    }

    [HttpPost("redeem")]
    [Authorize(Roles = "Student,Admin,Superintendente,Teacher")]
    [ProducesResponseType<RewardRedemption>(201)]
    [ProducesResponseType<ProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Redeem([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] RedeemRewardRequest request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var reward = await db.Rewards.SingleOrDefaultAsync(x => x.Id == request.RewardId && x.ChurchId == churchId && x.IsActive, cancellationToken);
        if (reward is null)
            return Problem(statusCode: 404, title: "Recompensa inexistente", detail: "Recompensa não encontrada nesta igreja.");
        if (reward.Stock <= 0)
            return Problem(statusCode: 409, title: "Sem estoque", detail: "Esta recompensa não possui estoque disponível.");

        var userIdValue = User.FindFirst("sub")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdValue, out var userId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário não identificado.");

        var student = await db.Students.SingleOrDefaultAsync(x => x.ChurchId == churchId && x.UserId == userId, cancellationToken);
        if (student is null)
            return Problem(statusCode: 400, title: "Aluno inexistente", detail: "O usuário não está vinculado a um aluno nesta igreja.");

        var balance = await db.StudentXpBalances.SingleOrDefaultAsync(x => x.ChurchId == churchId && x.StudentId == student.Id, cancellationToken);
        if (balance is null || balance.Balance < reward.XpCost)
            return Problem(statusCode: 409, title: "Saldo insuficiente", detail: "O aluno não possui XP suficiente para resgatar esta recompensa.");

        balance.Add(-reward.XpCost);
        reward.ConsumeStock();

        var redemption = new RewardRedemption(churchId, student.Id, reward.Id, reward.XpCost);
        db.RewardRedemptions.Add(redemption);

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return StatusCode(201, redemption);
    }

    [HttpPut("{rewardId:guid}")]
    [Authorize(Roles = "Admin,Superintendente")]
    public async Task<IActionResult> Update([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid rewardId, [FromBody] UpdateRewardRequest request, CancellationToken cancellationToken)
    {
        var reward = await db.Rewards.SingleOrDefaultAsync(
            x => x.Id == rewardId && x.ChurchId == churchId,
            cancellationToken);
        if (reward is null)
            return Problem(statusCode: 404, title: "Recompensa inexistente", detail: "Recompensa não encontrada nesta igreja.");
        try
        {
            reward.UpdateDetails(request.Name, request.Description, request.XpCost, request.Stock);
            await db.SaveChangesAsync(cancellationToken);
            return Ok(new RewardResponse(reward.Id, reward.Name, reward.Description, reward.XpCost, reward.Stock, reward.IsActive));
        }
        catch (ArgumentException failure)
        {
            return Problem(statusCode: 422, title: "Dados inválidos", detail: failure.Message);
        }
    }

    [HttpDelete("{rewardId:guid}")]
    [Authorize(Roles = "Admin,Superintendente")]
    public async Task<IActionResult> Deactivate([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid rewardId, CancellationToken cancellationToken)
    {
        var reward = await db.Rewards.SingleOrDefaultAsync(
            x => x.Id == rewardId && x.ChurchId == churchId,
            cancellationToken);
        if (reward is null)
            return Problem(statusCode: 404, title: "Recompensa inexistente", detail: "Recompensa não encontrada nesta igreja.");
        reward.Deactivate();
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
