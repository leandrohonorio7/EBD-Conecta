namespace EBDConecta.Api.Auth;

public sealed record RegisterRequest(
    string DisplayName,
    string Email,
    string Password,
    string? ChurchInviteCode,
    Guid? ChurchId,
    string Role);

public sealed record LoginRequest(string Email, string Password);
public sealed record RefreshRequest(string RefreshToken);
public sealed record AuthResponse(string AccessToken, string RefreshToken, MeResponse User);
public sealed record MembershipResponse(Guid ChurchId, string ChurchName, string Role, string? ClassId, string? ClassName);
public sealed record MeResponse(Guid Id, string DisplayName, string Email, string? PhotoUrl, IReadOnlyCollection<MembershipResponse> Memberships);
