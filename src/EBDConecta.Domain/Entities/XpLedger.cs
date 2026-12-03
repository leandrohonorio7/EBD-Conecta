namespace EBDConecta.Domain.Entities;

public enum XpEventType
{
    Attendance = 0,
    OnTimeAttendance = 1,
    LessonReading = 2,
    Quiz = 3,
    PracticalChallenge = 4,
    AdminAdjustment = 5
}

public sealed class XpLedger : TenantEntity
{
    public Guid StudentId { get; private set; }
    public XpEventType EventType { get; private set; }
    public int Points { get; private set; }
    public Guid? ReferenceId { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;

    private XpLedger() { }

    public XpLedger(Guid churchId, Guid studentId, XpEventType eventType, int points, Guid? referenceId, string idempotencyKey)
    {
        if (churchId == Guid.Empty || studentId == Guid.Empty) throw new ArgumentException("ChurchId e StudentId são obrigatórios.");
        if (string.IsNullOrWhiteSpace(idempotencyKey)) throw new ArgumentException("IdempotencyKey é obrigatório.");

        ChurchId = churchId;
        StudentId = studentId;
        EventType = eventType;
        Points = points;
        ReferenceId = referenceId;
        IdempotencyKey = idempotencyKey;
    }
}

public sealed class StudentXpBalance : TenantEntity
{
    public Guid StudentId { get; private set; }
    public int Balance { get; private set; }

    private StudentXpBalance() { }

    public StudentXpBalance(Guid churchId, Guid studentId)
    {
        ChurchId = churchId;
        StudentId = studentId;
        Balance = 0;
    }

    public void Add(int points)
    {
        if (points < 0 && Balance + points < 0)
            throw new InvalidOperationException("Saldo de XP não pode ficar negativo.");

        Balance += points;
        MarkUpdated();
    }
}
