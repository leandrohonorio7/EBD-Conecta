using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EBDConecta.Api.Controllers;

public sealed record CreateQuizRequest(Guid LessonId, string Title, IReadOnlyCollection<CreateQuizQuestionRequest> Questions);
public sealed record CreateQuizQuestionRequest(string Prompt, IReadOnlyCollection<string> Options, int CorrectOptionIndex, string Feedback, string BibleReference, int Points);
public sealed record SubmitQuizRequest(Guid QuizId, string AttemptId, IReadOnlyCollection<int> Answers);

[ApiController]
[Authorize]
[Route("api/v1/quizzes")]
public sealed class QuizController(EBDConectaDbContext db) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType(201)]
    public async Task<IActionResult> Create([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] CreateQuizRequest request,
        CancellationToken cancellationToken)
    {
        if (churchId == Guid.Empty || string.IsNullOrWhiteSpace(request.Title) || request.Questions.Count == 0)
            return Problem(statusCode: 400, title: "Dados inválidos", detail: "Informe lição, título e ao menos uma pergunta.");

        var lessonExists = await db.Lessons.AnyAsync(x => x.Id == request.LessonId && x.ChurchId == churchId, cancellationToken);
        if (!lessonExists)
            return Problem(statusCode: 404, title: "Lição inexistente", detail: "Lição não encontrada nesta igreja.");

        var quiz = new Quiz(churchId, request.LessonId, request.Title);
        db.Quizzes.Add(quiz);

        var position = 0;
        foreach (var questionRequest in request.Questions)
        {
            if (questionRequest.Options.Count < 2 || questionRequest.CorrectOptionIndex < 0 ||
                questionRequest.CorrectOptionIndex >= questionRequest.Options.Count)
                return Problem(statusCode: 400, title: "Questão inválida", detail: "Cada questão precisa de alternativas válidas e índice correto.");

            db.QuizQuestions.Add(new QuizQuestion(
                quiz.Id,
                questionRequest.Prompt,
                JsonSerializer.Serialize(questionRequest.Options),
                questionRequest.CorrectOptionIndex,
                questionRequest.Feedback,
                questionRequest.BibleReference,
                questionRequest.Points,
                position++));
        }

        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(201, new { quiz.Id, quiz.Title });
    }

    [HttpGet("{quizId:guid}")]
    public async Task<IActionResult> Get([FromHeader(Name = "X-Church-Id")] Guid churchId,
        Guid quizId,
        CancellationToken cancellationToken)
    {
        var quiz = await db.Quizzes.AsNoTracking().SingleOrDefaultAsync(x => x.Id == quizId && x.ChurchId == churchId, cancellationToken);
        if (quiz is null)
            return Problem(statusCode: 404, title: "Quiz inexistente", detail: "Quiz não encontrado nesta igreja.");

        var questions = await db.QuizQuestions
            .Where(x => x.QuizId == quizId)
            .OrderBy(x => x.Position)
            .Select(x => new
            {
                x.Id,
                x.Prompt,
                Options = JsonSerializer.Deserialize<IReadOnlyCollection<string>>(x.OptionsJson, (JsonSerializerOptions?)null)!,
                x.Feedback,
                x.BibleReference,
                x.Points,
                x.Position
            })
            .ToListAsync(cancellationToken);

        return Ok(new { quiz.Id, quiz.Title, Questions = questions });
    }

    [HttpPost("submit")]
    [Authorize(Roles = "Student,Admin,Teacher")]
    public async Task<IActionResult> Submit([FromHeader(Name = "X-Church-Id")] Guid churchId,
        [FromBody] SubmitQuizRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.AttemptId))
            return Problem(statusCode: 400, title: "Tentativa obrigatória", detail: "Informe AttemptId para idempotência.");

        var quiz = await db.Quizzes.AsNoTracking().SingleOrDefaultAsync(x => x.Id == request.QuizId && x.ChurchId == churchId, cancellationToken);
        if (quiz is null)
            return Problem(statusCode: 404, title: "Quiz inexistente", detail: "Quiz não encontrado nesta igreja.");

        var idempotencyKey = $"quiz:{request.AttemptId}";
        var existing = await db.XpLedgers.AnyAsync(x => x.ChurchId == churchId && x.IdempotencyKey == idempotencyKey, cancellationToken);
        if (existing)
            return Ok(new { AttemptId = request.AttemptId, AlreadySubmitted = true });

        var questions = await db.QuizQuestions.Where(x => x.QuizId == request.QuizId).OrderBy(x => x.Position).ToListAsync(cancellationToken);
        var correct = 0;
        var points = 0;

        var answers = request.Answers.ToArray();
        for (var index = 0; index < questions.Count && index < answers.Length; index++)
        {
            if (answers[index] == questions[index].CorrectOptionIndex)
            {
                correct++;
                points += questions[index].Points;
            }
        }

        var userIdValue = User.FindFirst("sub")?.Value;
        if (!Guid.TryParse(userIdValue, out var userId))
            return Problem(statusCode: 401, title: "Sessão inválida", detail: "Usuário não identificado.");

        var student = await db.Students.SingleOrDefaultAsync(x => x.ChurchId == churchId && x.UserId == userId, cancellationToken);
        if (student is null)
            return Problem(statusCode: 400, title: "Aluno não encontrado", detail: "Complete o vínculo do usuário com o aluno.");

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.XpLedgers.Add(new XpLedger(churchId, student.Id, XpEventType.Quiz, points, quiz.Id, idempotencyKey));

        var balance = await db.StudentXpBalances.SingleOrDefaultAsync(x => x.ChurchId == churchId && x.StudentId == student.Id, cancellationToken);
        if (balance is null)
        {
            balance = new StudentXpBalance(churchId, student.Id);
            db.StudentXpBalances.Add(balance);
        }
        balance.Add(points);

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(new { AttemptId = request.AttemptId, Correct = correct, Total = questions.Count, Points = points, AlreadySubmitted = false });
    }
}
