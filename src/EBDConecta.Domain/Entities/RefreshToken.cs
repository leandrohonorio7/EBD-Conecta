namespace EBDConecta.Domain.Entities;

public sealed class RefreshToken : EntityBase
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public string FamilyId { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }

    private RefreshToken() { }

    public RefreshToken(Guid userId, string tokenHash, string familyId, DateTimeOffset expiresAt)
    {
        if (userId == Guid.Empty) throw new ArgumentException("UserId é obrigatório.");
        if (string.IsNullOrWhiteSpace(tokenHash) || string.IsNullOrWhiteSpace(familyId))
            throw new ArgumentException("Hash e família do refresh token são obrigatórios.");

        UserId = userId;
        TokenHash = tokenHash;
        FamilyId = familyId;
        ExpiresAt = expiresAt;
    }

    public void Revoke() => RevokedAt = DateTimeOffset.UtcNow;
}
