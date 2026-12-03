namespace EBDConecta.Domain.Entities;

public enum AttendanceSource
{
    Teacher = 0,
    QrCode = 1,
    OfflineSync = 2
}

public sealed class Attendance : TenantEntity
{
    public Guid ClassId { get; private set; }
    public Guid LessonId { get; private set; }
    public Guid StudentId { get; private set; }
    public bool Present { get; private set; }
    public bool BroughtBible { get; private set; }
    public bool BroughtMagazine { get; private set; }
    public decimal? OfferingAmount { get; private set; }
    public bool IsVisitor { get; private set; }
    public bool IsOnTime { get; private set; }
    public AttendanceSource Source { get; private set; }
    public string? ClientOperationId { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }

    private Attendance() { }

    public Attendance(Guid churchId, Guid classId, Guid lessonId, Guid studentId, bool present,
        bool broughtBible, bool isVisitor, bool isOnTime, AttendanceSource source, string? clientOperationId = null,
        bool broughtMagazine = false, decimal? offeringAmount = null)
    {
        if (churchId == Guid.Empty || classId == Guid.Empty || lessonId == Guid.Empty || studentId == Guid.Empty)
            throw new ArgumentException("Dados obrigatórios da chamada não podem ser vazios.");

        ChurchId = churchId;
        ClassId = classId;
        LessonId = lessonId;
        StudentId = studentId;
        Present = present;
        BroughtBible = broughtBible;
        BroughtMagazine = broughtMagazine;
        OfferingAmount = offeringAmount;
        IsVisitor = isVisitor;
        IsOnTime = isOnTime;
        Source = source;
        ClientOperationId = clientOperationId;
        RecordedAt = DateTimeOffset.UtcNow;
    }
}
