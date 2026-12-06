namespace EBDConecta.Domain.Entities;

public sealed class Lesson : TenantEntity
{
    public string Title { get; private set; } = string.Empty;
    public DateOnly LessonDate { get; private set; }
    public string BibleReference { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;
    public string PracticalChallenge { get; private set; } = string.Empty;

    private Lesson() { }

    public Lesson(Guid churchId, string title, DateOnly lessonDate, string bibleReference, string summary, string practicalChallenge)
    {
        if (churchId == Guid.Empty) throw new ArgumentException("ChurchId é obrigatório.");
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Título da lição é obrigatório.");

        ChurchId = churchId;
        Title = title.Trim();
        LessonDate = lessonDate;
        BibleReference = bibleReference.Trim();
        Summary = summary.Trim();
        PracticalChallenge = practicalChallenge.Trim();
    }

    public void UpdateDetails(string title, DateOnly lessonDate, string bibleReference, string summary, string practicalChallenge)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Título da lição é obrigatório.");
        Title = title.Trim();
        LessonDate = lessonDate;
        BibleReference = bibleReference.Trim();
        Summary = summary.Trim();
        PracticalChallenge = practicalChallenge.Trim();
        MarkUpdated();
    }

}
