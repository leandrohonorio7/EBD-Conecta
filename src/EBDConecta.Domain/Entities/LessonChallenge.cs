namespace EBDConecta.Domain.Entities;

public sealed class LessonChallenge : TenantEntity
{
    public Guid LessonId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public DateOnly Deadline { get; private set; }
    public int XpReward { get; private set; }

    private LessonChallenge() { }

    public LessonChallenge(Guid churchId, Guid lessonId, string title, DateOnly deadline, int xpReward)
    {
        if (churchId == Guid.Empty || lessonId == Guid.Empty) throw new ArgumentException("ChurchId e LessonId são obrigatórios.");
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Título do desafio é obrigatório.");
        if (xpReward < 0) throw new ArgumentOutOfRangeException(nameof(xpReward));

        ChurchId = churchId;
        LessonId = lessonId;
        Title = title.Trim();
        Deadline = deadline;
        XpReward = xpReward;
    }
}

public sealed class ChallengeAcceptance : TenantEntity
{
    public Guid StudentId { get; private set; }
    public Guid LessonChallengeId { get; private set; }
    public DateTimeOffset AcceptedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; private set; }

    private ChallengeAcceptance() { }

    public ChallengeAcceptance(Guid churchId, Guid studentId, Guid lessonChallengeId)
    {
        ChurchId = churchId;
        StudentId = studentId;
        LessonChallengeId = lessonChallengeId;
    }
}
