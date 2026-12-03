namespace EBDConecta.Domain.Entities;

public sealed class Reward
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int XpCost { get; private set; }
    public int Stock { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Reward() { }

    public Reward(Guid churchId, string name, string? description, int xpCost, int stock)
    {
        ChurchId = churchId;
        Name = name;
        Description = description;
        XpCost = xpCost;
        Stock = stock;
    }

    public void ConsumeStock()
    {
        if (Stock <= 0) throw new InvalidOperationException("Não há estoque disponível.");
        Stock--;
    }
}

public sealed class RewardRedemption
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public Guid StudentId { get; private set; }
    public Guid RewardId { get; private set; }
    public int XpSpent { get; private set; }
    public string Status { get; private set; } = "Pending";
    public DateTimeOffset RequestedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DeliveredAt { get; private set; }

    private RewardRedemption() { }

    public RewardRedemption(Guid churchId, Guid studentId, Guid rewardId, int xpSpent)
    {
        ChurchId = churchId;
        StudentId = studentId;
        RewardId = rewardId;
        XpSpent = xpSpent;
    }

    public void Deliver() { Status = "Delivered"; DeliveredAt = DateTimeOffset.UtcNow; }
}
