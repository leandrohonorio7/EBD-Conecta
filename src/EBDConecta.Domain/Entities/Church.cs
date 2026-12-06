namespace EBDConecta.Domain.Entities;

public sealed class Church : EntityBase
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string InviteCode { get; private set; } = string.Empty;
    public string? LogoUrl { get; private set; }
    public string PrimaryColor { get; private set; } = "#3154c9";
    public bool IsActive { get; private set; } = true;

    private Church() { }

    public Church(string name, string slug, string inviteCode)
    {
        Name = name;
        Slug = slug;
        InviteCode = inviteCode;
    }

    public void UpdateDetails(string name, string slug, string inviteCode)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(slug)) throw new ArgumentException("Slug é obrigatório.");
        if (string.IsNullOrWhiteSpace(inviteCode)) throw new ArgumentException("Código de convite é obrigatório.");
        Name = name.Trim();
        Slug = slug.Trim();
        InviteCode = inviteCode.Trim().ToUpperInvariant();
        MarkUpdated();
    }
}
