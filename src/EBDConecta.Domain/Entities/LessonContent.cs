namespace EBDConecta.Domain.Entities;

public sealed class Pill
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public Guid? LessonId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public DateOnly PublishDate { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Pill() { }

    public Pill(Guid churchId, Guid? lessonId, string title, string content, DateOnly publishDate)
    {
        ChurchId = churchId;
        LessonId = lessonId;
        Title = title;
        Content = content;
        PublishDate = publishDate;
    }
}

public sealed class Quiz
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public Guid LessonId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    private Quiz() { }

    public Quiz(Guid churchId, Guid lessonId, string title)
    {
        ChurchId = churchId;
        LessonId = lessonId;
        Title = title;
    }
}

public sealed class QuizQuestion
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid QuizId { get; private set; }
    public string Prompt { get; private set; } = string.Empty;
    public string OptionsJson { get; private set; } = "[]";
    public int CorrectOptionIndex { get; private set; }
    public string Feedback { get; private set; } = string.Empty;
    public string BibleReference { get; private set; } = string.Empty;
    public int Points { get; private set; }
    public int Position { get; private set; }

    private QuizQuestion() { }

    public QuizQuestion(Guid quizId, string prompt, string optionsJson, int correctOptionIndex,
        string feedback, string bibleReference, int points, int position)
    {
        QuizId = quizId;
        Prompt = prompt;
        OptionsJson = optionsJson;
        CorrectOptionIndex = correctOptionIndex;
        Feedback = feedback;
        BibleReference = bibleReference;
        Points = points;
        Position = position;
    }
}
