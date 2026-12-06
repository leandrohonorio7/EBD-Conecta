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

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Título é obrigatório.");
        Title = title.Trim();
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}

public sealed class QuizAttempt
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid ChurchId { get; private set; }
    public Guid StudentId { get; private set; }
    public Guid QuizId { get; private set; }
    public string AttemptId { get; private set; } = string.Empty;
    public int CorrectCount { get; private set; }
    public int TotalCount { get; private set; }
    public int Points { get; private set; }
    public DateTimeOffset SubmittedAt { get; private set; } = DateTimeOffset.UtcNow;

    private QuizAttempt() { }

    public QuizAttempt(Guid churchId, Guid studentId, Guid quizId, string attemptId, int correctCount, int totalCount, int points)
    {
        ChurchId = churchId;
        StudentId = studentId;
        QuizId = quizId;
        AttemptId = attemptId;
        CorrectCount = correctCount;
        TotalCount = totalCount;
        Points = points;
    }
}

public sealed class QuizAnswer
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid AttemptId { get; private set; }
    public Guid QuestionId { get; private set; }
    public int SelectedOptionIndex { get; private set; }
    public bool IsCorrect { get; private set; }

    private QuizAnswer() { }

    public QuizAnswer(Guid attemptId, Guid questionId, int selectedOptionIndex, bool isCorrect)
    {
        AttemptId = attemptId;
        QuestionId = questionId;
        SelectedOptionIndex = selectedOptionIndex;
        IsCorrect = isCorrect;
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

    public void UpdateDetails(string prompt, string optionsJson, int correctOptionIndex,
        string feedback, string bibleReference, int points, int position)
    {
        if (string.IsNullOrWhiteSpace(prompt)) throw new ArgumentException("Pergunta é obrigatória.");
        if (correctOptionIndex < 0) throw new ArgumentOutOfRangeException(nameof(correctOptionIndex));
        Prompt = prompt.Trim();
        OptionsJson = optionsJson;
        CorrectOptionIndex = correctOptionIndex;
        Feedback = feedback.Trim();
        BibleReference = bibleReference.Trim();
        Points = points;
        Position = position;
    }
}
