namespace EBDConecta.Domain.Entities;

public enum MembershipRole
{
    Student = 0,
    Teacher = 1,
    Admin = 2,
    Pastor = 3,
    Superintendente = 4
}

public sealed class ChurchMembership : TenantEntity
{
    public Guid UserId { get; private set; }
    public MembershipRole Role { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ChurchMembership() { }

    public ChurchMembership(Guid churchId, Guid userId, MembershipRole role)
    {
        if (churchId == Guid.Empty || userId == Guid.Empty)
            throw new ArgumentException("ChurchId e UserId são obrigatórios.");

        ChurchId = churchId;
        UserId = userId;
        Role = role;
    }

    public void UpdateRole(MembershipRole role)
    {
        Role = role;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}
