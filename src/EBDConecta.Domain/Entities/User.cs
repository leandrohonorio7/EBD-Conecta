namespace EBDConecta.Domain.Entities;

public sealed class User : EntityBase
{
    public string DisplayName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string? PhotoUrl { get; private set; }
    public bool IsActive { get; private set; } = true;

    private User() { }

    public User(string displayName, string email, string passwordHash)
    {
        DisplayName = displayName;
        Email = email;
        PasswordHash = passwordHash;
    }

    public void SetPhotoUrl(string? photoUrl)
    {
        PhotoUrl = photoUrl;
    }

    public void UpdateProfile(string displayName, string email)
    {
        if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("Nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email é obrigatório.");
        DisplayName = displayName.Trim();
        Email = email.Trim().ToLowerInvariant();
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }
}
