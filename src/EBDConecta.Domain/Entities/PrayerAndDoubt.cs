namespace EBDConecta.Domain.Entities;

public enum PrayerKind
{
    Prayer = 0,
    Gratitude = 1
}

public enum PrayerReactionType
{
    Like = 0,
    Praying = 1
}

public sealed class PrayerReaction
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid PostId { get; private set; }
    public Guid UserId { get; private set; }
    public PrayerReactionType Type { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private PrayerReaction() { }

    public PrayerReaction(Guid postId, Guid userId, PrayerReactionType type)
    {
        PostId = postId;
        UserId = userId;
        Type = type;
    }

    public void ChangeType(PrayerReactionType type)
    {
        Type = type;
    }
}

public sealed class PrayerPost
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public Guid ClassId { get; private set; }
    public Guid UserId { get; private set; }
    public PrayerKind Kind { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public bool IsAnonymous { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private PrayerPost() { }

    public PrayerPost(Guid churchId, Guid classId, Guid userId, PrayerKind kind, string text, bool isAnonymous)
    {
        ChurchId = churchId;
        ClassId = classId;
        UserId = userId;
        Kind = kind;
        Text = text;
        IsAnonymous = isAnonymous;
    }
}

public sealed class StudentDoubt
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public Guid ClassId { get; private set; }
    public Guid? LessonId { get; private set; }
    public Guid UserId { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public bool IsAnonymous { get; private set; }
    public string? TeacherResponse { get; private set; }
    public DateTimeOffset? AnsweredAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private StudentDoubt() { }

    public StudentDoubt(Guid churchId, Guid classId, Guid? lessonId, Guid userId, string text, bool isAnonymous)
    {
        ChurchId = churchId;
        ClassId = classId;
        LessonId = lessonId;
        UserId = userId;
        Text = text;
        IsAnonymous = isAnonymous;
    }

    public void Respond(string response)
    {
        TeacherResponse = response;
        AnsweredAt = DateTimeOffset.UtcNow;
    }
}
