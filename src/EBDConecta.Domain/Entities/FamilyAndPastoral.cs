namespace EBDConecta.Domain.Entities;

public enum FamilyLinkStatus
{
    Pending = 0,
    Active = 1,
    Revoked = 2
}

public sealed class FamilyMembership
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public Guid ResponsibleUserId { get; private set; }
    public Guid StudentId { get; private set; }
    public FamilyLinkStatus Status { get; private set; } = FamilyLinkStatus.Pending;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ActivatedAt { get; private set; }

    private FamilyMembership() { }

    public FamilyMembership(Guid churchId, Guid responsibleUserId, Guid studentId)
    {
        if (churchId == Guid.Empty || responsibleUserId == Guid.Empty || studentId == Guid.Empty)
            throw new ArgumentException("Dados do vínculo familiar são obrigatórios.");

        ChurchId = churchId;
        ResponsibleUserId = responsibleUserId;
        StudentId = studentId;
    }

    public void Activate()
    {
        Status = FamilyLinkStatus.Active;
        ActivatedAt = DateTimeOffset.UtcNow;
    }

    public void Revoke()
    {
        Status = FamilyLinkStatus.Revoked;
    }
}

public enum PastoralFollowUpStatus
{
    Open = 0,
    Contacted = 1,
    Scheduled = 2,
    Completed = 3,
    Closed = 4
}

public sealed class PastoralFollowUp
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public Guid ClassId { get; private set; }
    public Guid StudentId { get; private set; }
    public Guid? DoubtId { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public PastoralFollowUpStatus Status { get; private set; } = PastoralFollowUpStatus.Open;
    public string? Notes { get; private set; }
    public string? WhatsAppLink { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    private PastoralFollowUp() { }

    public PastoralFollowUp(Guid churchId, Guid classId, Guid studentId, Guid? doubtId, Guid ownerUserId)
    {
        if (churchId == Guid.Empty || classId == Guid.Empty || studentId == Guid.Empty || ownerUserId == Guid.Empty)
            throw new ArgumentException("Dados do acompanhamento pastoral são obrigatórios.");

        ChurchId = churchId;
        ClassId = classId;
        StudentId = studentId;
        DoubtId = doubtId;
        OwnerUserId = ownerUserId;
    }

    public void UpdateStatus(PastoralFollowUpStatus status, string? notes, string? whatsAppLink)
    {
        Status = status;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        WhatsAppLink = string.IsNullOrWhiteSpace(whatsAppLink) ? null : whatsAppLink.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
