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
}
