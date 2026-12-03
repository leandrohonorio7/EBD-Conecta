namespace EBDConecta.Domain.Entities;

public sealed class QrAttendanceSession : TenantEntity
{
    public Guid ClassId { get; private set; }
    public Guid LessonId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    private QrAttendanceSession() { }

    public QrAttendanceSession(Guid churchId, Guid classId, Guid lessonId, string tokenHash, DateTimeOffset expiresAt)
    {
        if (churchId == Guid.Empty || classId == Guid.Empty || lessonId == Guid.Empty)
            throw new ArgumentException("ChurchId, ClassId e LessonId são obrigatórios.");
        if (string.IsNullOrWhiteSpace(tokenHash)) throw new ArgumentException("Token do QR é obrigatório.");

        ChurchId = churchId;
        ClassId = classId;
        LessonId = lessonId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
    }
}
