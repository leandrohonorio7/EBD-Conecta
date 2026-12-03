namespace EBDConecta.Domain.Entities;

public abstract class EntityBase
{
    public Guid Id { get; protected set; } = Guid.CreateVersion7();
    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; protected set; }

    public void MarkUpdated() => UpdatedAt = DateTimeOffset.UtcNow;
}

public abstract class TenantEntity : EntityBase
{
    public Guid ChurchId { get; protected set; }
}
