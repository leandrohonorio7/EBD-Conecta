using EBDConecta.Domain.Entities;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Api.Auth;

public sealed class DatabaseSeeder(
    EBDConectaDbContext db,
    PasswordHasher passwordHasher,
    ILogger<DatabaseSeeder> logger)
{
    public static readonly Guid ChurchId = Guid.Parse("e2f85d0c-6f0e-4bb3-b0f1-7a4a61ab1001");

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var church = await db.Churches.SingleOrDefaultAsync(x => x.Id == ChurchId, cancellationToken);
        if (church is null)
        {
            church = new Church(
                "Igreja Metodista Wesleyana do Centro do Rio de Janeiro (IMW Centro RJ)",
                "imw-centro-rj",
                "IMW-CENTRO-RJ");
            typeof(Church).GetProperty(nameof(Church.Id))?.SetValue(church, ChurchId);
            db.Churches.Add(church);
            await db.SaveChangesAsync(cancellationToken);
        }
        else
        {
            typeof(Church).GetProperty(nameof(Church.Name))?.SetValue(church, "Igreja Metodista Wesleyana do Centro do Rio de Janeiro (IMW Centro RJ)");
            typeof(Church).GetProperty(nameof(Church.Slug))?.SetValue(church, "imw-centro-rj");
            typeof(Church).GetProperty(nameof(Church.InviteCode))?.SetValue(church, "IMW-CENTRO-RJ");
        }

        var accounts = new[]
        {
            new { Id = Guid.Parse("c821d7d7-43c8-49a7-a435-20f3a3a0d101"), Name = "Administrador EBD", Email = "admin@ebdconecta.local", Password = "EBD@Admin2026!", Role = MembershipRole.Admin },
            new { Id = Guid.Parse("9f0eaed4-0e15-4cb0-a3bb-5bc09bbd9c02"), Name = "Maria Professora", Email = "professor@ebdconecta.local", Password = "EBD@Prof2026!", Role = MembershipRole.Teacher },
            new { Id = Guid.Parse("3ce6df07-87ef-49ae-b8d5-ea20efb4a103"), Name = "Edson Paes", Email = "pastor@ebdconecta.local", Password = "EBD@Pastor2026!", Role = MembershipRole.Pastor },
            new { Id = Guid.Parse("a8d2f2fe-9aa8-4be9-8901-8a7644f9d301"), Name = "Lucas Silva", Email = "lucas@ebdconecta.local", Password = "EBD@Aluno2026!", Role = MembershipRole.Student },
            new { Id = Guid.Parse("d6a329d1-d1c5-40cf-a2e2-dfd1e9f6d104"), Name = "Beatriz Costa", Email = "beatriz@ebdconecta.local", Password = "EBD@Aluno2026!", Role = MembershipRole.Student },
            new { Id = Guid.Parse("76c9e7af-e3e3-4a18-9612-ebd0a7ebd105"), Name = "Mateus Rocha", Email = "mateus@ebdconecta.local", Password = "EBD@Aluno2026!", Role = MembershipRole.Student },
            new { Id = Guid.Parse("f3eb5f78-0b30-4fd7-af5e-f17898ebd106"), Name = "Ana Paula", Email = "ana@ebdconecta.local", Password = "EBD@Aluno2026!", Role = MembershipRole.Student },
            new { Id = Guid.Parse("b7c5fc2d-e955-47cb-9bf1-a6b98ebd1070"), Name = "Gabriel Mendes", Email = "gabriel@ebdconecta.local", Password = "EBD@Aluno2026!", Role = MembershipRole.Student },
            new { Id = Guid.Parse("6b2d7e21-0dc9-4a9d-b1c5-11eb3d0c4101"), Name = "Leandro Honorio Lima", Email = "leandrohonorio7@gmail.com", Password = "EBD@Super2026!", Role = MembershipRole.Superintendente },
            new { Id = Guid.Parse("42bb7742-0a5f-4d3a-bf20-77e1b7bb4102"), Name = "Shirley Pereira Vasconcelos Honorio", Email = "shirley177@gmail.com", Password = "EBD@Aluno2026!", Role = MembershipRole.Student },
            new { Id = Guid.Parse("dce0c64c-fbc6-4d6d-96e5-8a1244bc4103"), Name = "Bruno Brito", Email = "brunodebritosampaio@gmail.com", Password = "EBD@Aluno2026!", Role = MembershipRole.Student }
        };

        var usersById = new Dictionary<Guid, User>();
        foreach (var account in accounts)
        {
            var user = await db.Users.SingleOrDefaultAsync(
                x => x.Id == account.Id || x.Email == account.Email,
                cancellationToken);
            if (user is null)
            {
                user = new User(account.Name, account.Email, passwordHasher.Hash(account.Password));
                typeof(User).GetProperty(nameof(User.Id))?.SetValue(user, account.Id);
                db.Users.Add(user);
                await db.SaveChangesAsync(cancellationToken);
            }

            usersById[account.Id] = user;
            var membership = await db.ChurchMemberships.SingleOrDefaultAsync(
                x => x.ChurchId == ChurchId && x.UserId == user.Id,
                cancellationToken);
            if (membership is null)
                db.ChurchMemberships.Add(new ChurchMembership(ChurchId, user.Id, account.Role));
        }

        var classes = new[]
        {
            (Id: Guid.Parse("4a3b2c1d-1001-4abc-9001-000000000001"), Name: "Turma Jovens", Age: "15 a 29 anos", Theme: "Fé na prática"),
            (Id: Guid.Parse("4a3b2c1d-1001-4abc-9001-000000000002"), Name: "Turma Adolescentes", Age: "12 a 14 anos", Theme: "Vida com propósito"),
            (Id: Guid.Parse("4a3b2c1d-1001-4abc-9001-000000000003"), Name: "Turma Adultos", Age: "30 anos ou mais", Theme: "Palavra que transforma")
        };

        var churchClasses = new Dictionary<string, ChurchClass>();
        foreach (var item in classes)
        {
            var churchClass = await db.ChurchClasses.SingleOrDefaultAsync(
                x => x.ChurchId == ChurchId && (x.Id == item.Id || x.Name == item.Name),
                cancellationToken);
            if (churchClass is null)
            {
                churchClass = new ChurchClass(ChurchId, item.Name, item.Age, item.Theme);
                typeof(ChurchClass).GetProperty(nameof(ChurchClass.Id))?.SetValue(churchClass, item.Id);
                db.ChurchClasses.Add(churchClass);
                await db.SaveChangesAsync(cancellationToken);
            }
            churchClasses[item.Name] = churchClass;
        }

        var students = new[]
        {
            (Id: Guid.Parse("7db8b00b-2001-4abc-9002-000000000001"), UserId: (Guid?)accounts[3].Id, Name: "Lucas Silva", Class: "Turma Jovens"),
            (Id: Guid.Parse("7db8b00b-2001-4abc-9002-000000000002"), UserId: (Guid?)accounts[4].Id, Name: "Beatriz Costa", Class: "Turma Jovens"),
            (Id: Guid.Parse("7db8b00b-2001-4abc-9002-000000000003"), UserId: (Guid?)accounts[5].Id, Name: "Mateus Rocha", Class: "Turma Jovens"),
            (Id: Guid.Parse("7db8b00b-2001-4abc-9002-000000000004"), UserId: (Guid?)accounts[6].Id, Name: "Ana Paula", Class: "Turma Jovens"),
            (Id: Guid.Parse("7db8b00b-2001-4abc-9002-000000000005"), UserId: (Guid?)accounts[7].Id, Name: "Gabriel Mendes", Class: "Turma Jovens"),
            (Id: Guid.Parse("7db8b00b-2001-4abc-9002-000000000006"), UserId: (Guid?)null, Name: "Sofia Almeida", Class: "Turma Adolescentes"),
            (Id: Guid.Parse("7db8b00b-2001-4abc-9002-000000000007"), UserId: (Guid?)accounts[9].Id, Name: "Shirley Pereira Vasconcelos Honorio", Class: "Turma Adultos"),
            (Id: Guid.Parse("7db8b00b-2001-4abc-9002-000000000008"), UserId: (Guid?)accounts[10].Id, Name: "Bruno Brito", Class: "Turma Jovens")
        };

        var studentEntities = new Dictionary<string, Student>();
        foreach (var item in students)
        {
            var student = await db.Students.SingleOrDefaultAsync(
                x => x.ChurchId == ChurchId && (x.Id == item.Id || x.DisplayName == item.Name),
                cancellationToken);
            if (student is null)
            {
                student = new Student(ChurchId, item.Name, item.UserId);
                typeof(Student).GetProperty(nameof(Student.Id))?.SetValue(student, item.Id);
                db.Students.Add(student);
                await db.SaveChangesAsync(cancellationToken);
            }
            studentEntities[item.Name] = student;

            var churchClass = churchClasses[item.Class];
            var enrolled = await db.ClassEnrollments.AnyAsync(
                x => x.ChurchId == ChurchId && x.ClassId == churchClass.Id && x.StudentId == student.Id,
                cancellationToken);
            if (!enrolled)
                db.ClassEnrollments.Add(new ClassEnrollment(ChurchId, churchClass.Id, student.Id));
        }

        await db.SaveChangesAsync(cancellationToken);

        var lessons = new[]
        {
            (Id: Guid.Parse("8ac0a00c-3001-4abc-9003-000000000001"), Title: "Ouvintes ou praticantes?", Date: new DateOnly(2026, 12, 6), Bible: "Tiago 2", Summary: "A fé verdadeira se manifesta em atitudes concretas de amor ao próximo.", Challenge: "Pratique um ato concreto de cuidado nesta semana."),
            (Id: Guid.Parse("8ac0a00c-3001-4abc-9003-000000000002"), Title: "A língua que edifica", Date: new DateOnly(2026, 12, 13), Bible: "Tiago 3", Summary: "Nossa fala revela o estado do coração e pode abençoar ou ferir.", Challenge: "Exerça palavras de encorajamento todos os dias."),
            (Id: Guid.Parse("8ac0a00c-3001-4abc-9003-000000000003"), Title: "Sabedoria que vem do alto", Date: new DateOnly(2026, 12, 20), Bible: "Tiago 3:13-18", Summary: "A sabedoria divina produz paz, misericórdia e frutos de justiça.", Challenge: "Procure resolver um conflito com mansidão e misericórdia.")
        };

        var lessonEntities = new Dictionary<Guid, Lesson>();
        foreach (var item in lessons)
        {
            var lesson = await db.Lessons.SingleOrDefaultAsync(
                x => x.ChurchId == ChurchId && (x.Id == item.Id || x.Title == item.Title),
                cancellationToken);
            if (lesson is null)
            {
                lesson = new Lesson(ChurchId, item.Title, item.Date, item.Bible, item.Summary, item.Challenge);
                typeof(Lesson).GetProperty(nameof(Lesson.Id))?.SetValue(lesson, item.Id);
                db.Lessons.Add(lesson);
                await db.SaveChangesAsync(cancellationToken);
            }
            lessonEntities[item.Id] = lesson;

            var challenge = await db.LessonChallenges.SingleOrDefaultAsync(
                x => x.ChurchId == ChurchId && x.LessonId == lesson.Id && x.Title == item.Challenge,
                cancellationToken);
            if (challenge is null)
                db.LessonChallenges.Add(new LessonChallenge(ChurchId, lesson.Id, item.Challenge, item.Date, 30));
        }

        await db.SaveChangesAsync(cancellationToken);

        var quizLesson = lessonEntities.Values.OrderBy(x => x.LessonDate).First();
        var quiz = await db.Quizzes.SingleOrDefaultAsync(
            x => x.ChurchId == ChurchId && x.LessonId == quizLesson.Id,
            cancellationToken);
        if (quiz is null)
        {
            quiz = new Quiz(ChurchId, quizLesson.Id, "Quiz - Ouvintes ou praticantes?");
            db.Quizzes.Add(quiz);
            await db.SaveChangesAsync(cancellationToken);

            db.QuizQuestions.AddRange(
                new QuizQuestion(quiz.Id, "Segundo Tiago 2, a fé sem obras é?", "[\"Viva\",\"Morta\",\"Perfeita\"]", 1, "A fé sem obras não expressa transformação concreta.", "Tiago 2:17", 20, 1),
                new QuizQuestion(quiz.Id, "Quem devemos amar como a nós mesmos?", "[\"Somente os amigos\",\"O próximo\",\"Somente a família\"]", 1, "O amor ao próximo é o cumprimento da lei.", "Tiago 2:8", 20, 2),
                new QuizQuestion(quiz.Id, "Qual atitude mostra misericórdia?", "[\"Julgar\",\"Ignorar\",\"Cuidar do necessitado\"]", 2, "A misericórdia se manifesta em cuidado prático.", "Tiago 2:13", 20, 3));
        }

        await db.SaveChangesAsync(cancellationToken);

        var youths = churchClasses["Turma Jovens"];
        var ana = usersById[accounts[6].Id];
        var lucas = usersById[accounts[3].Id];
        var maria = usersById[accounts[1].Id];

        var posts = new[]
        {
            (Id: Guid.Parse("9b0f1001-4001-4abc-9004-000000000001"), User: ana, Kind: PrayerKind.Prayer, Text: "Orem pela cirurgia da minha mãe nesta sexta-feira.", Anonymous: false),
            (Id: Guid.Parse("9b0f1001-4001-4abc-9004-000000000002"), User: lucas, Kind: PrayerKind.Gratitude, Text: "Sou grato pela provisão de Deus nesta semana.", Anonymous: true),
            (Id: Guid.Parse("9b0f1001-4001-4abc-9004-000000000003"), User: maria, Kind: PrayerKind.Prayer, Text: "Peço sabedoria para as provas finais da faculdade.", Anonymous: false)
        };

        foreach (var item in posts)
        {
            var post = await db.PrayerPosts.SingleOrDefaultAsync(
                x => x.ChurchId == ChurchId && x.Id == item.Id,
                cancellationToken);
            if (post is null)
            {
                post = new PrayerPost(ChurchId, youths.Id, item.User.Id, item.Kind, item.Text, item.Anonymous);
                typeof(PrayerPost).GetProperty(nameof(PrayerPost.Id))?.SetValue(post, item.Id);
                db.PrayerPosts.Add(post);
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        var postOne = await db.PrayerPosts.SingleAsync(x => x.Id == posts[0].Id, cancellationToken);
        var postTwo = await db.PrayerPosts.SingleAsync(x => x.Id == posts[1].Id, cancellationToken);
        var reactionPairs = new[]
        {
            (Post: postOne, User: usersById[accounts[3].Id], Type: PrayerReactionType.Praying),
            (Post: postOne, User: usersById[accounts[4].Id], Type: PrayerReactionType.Praying),
            (Post: postOne, User: usersById[accounts[5].Id], Type: PrayerReactionType.Like),
            (Post: postOne, User: usersById[accounts[7].Id], Type: PrayerReactionType.Like),
            (Post: postTwo, User: usersById[accounts[3].Id], Type: PrayerReactionType.Like),
            (Post: postTwo, User: usersById[accounts[4].Id], Type: PrayerReactionType.Praying),
            (Post: postTwo, User: usersById[accounts[5].Id], Type: PrayerReactionType.Like)
        };

        foreach (var item in reactionPairs)
        {
            var reaction = await db.PrayerReactions.SingleOrDefaultAsync(
                x => x.PostId == item.Post.Id && x.UserId == item.User.Id,
                cancellationToken);
            if (reaction is null)
                db.PrayerReactions.Add(new PrayerReaction(item.Post.Id, item.User.Id, item.Type));
            else
                reaction.ChangeType(item.Type);
        }

        await db.SaveChangesAsync(cancellationToken);

        var anaStudent = studentEntities["Ana Paula"];
        var lucasStudent = studentEntities["Lucas Silva"];
        var pastor = usersById[accounts[2].Id];
        var followUp = await db.PastoralFollowUps.SingleOrDefaultAsync(
            x => x.ChurchId == ChurchId && x.StudentId == anaStudent.Id,
            cancellationToken);
        if (followUp is null)
        {
            followUp = new PastoralFollowUp(ChurchId, youths.Id, anaStudent.Id, null, pastor.Id);
            followUp.UpdateStatus(PastoralFollowUpStatus.Contacted, "Contato realizado pela equipe pastoral.", null);
            db.PastoralFollowUps.Add(followUp);
        }

        var rewards = new[]
        {
            (Name: "Caneca EBD Conecta", Description: "Caneca exclusiva da Escola Bíblica", Cost: 300, Stock: 10),
            (Name: "Caderno de estudos", Description: "Caderno para anotacoes semanais", Cost: 180, Stock: 20),
            (Name: "Escolher louvor", Description: "Escolha um louvor para a próxima aula", Cost: 150, Stock: 5)
        };
        foreach (var item in rewards)
        {
            if (!await db.Rewards.AnyAsync(x => x.ChurchId == ChurchId && x.Name == item.Name, cancellationToken))
                db.Rewards.Add(new Reward(ChurchId, item.Name, item.Description, item.Cost, item.Stock));
        }

        await db.SaveChangesAsync(cancellationToken);

        foreach (var student in new[] { lucasStudent, anaStudent })
        {
            var balance = await db.StudentXpBalances.SingleOrDefaultAsync(
                x => x.ChurchId == ChurchId && x.StudentId == student.Id,
                cancellationToken);
            if (balance is null)
            {
                balance = new StudentXpBalance(ChurchId, student.Id);
                balance.Add(student.Id == lucasStudent.Id ? 420 : 360);
                db.StudentXpBalances.Add(balance);
            }

            if (!await db.Attendances.AnyAsync(
                x => x.ChurchId == ChurchId && x.ClassId == youths.Id && x.StudentId == student.Id,
                cancellationToken))
            {
                db.Attendances.Add(new Attendance(
                    ChurchId,
                    youths.Id,
                    quizLesson.Id,
                    student.Id,
                    true,
                    true,
                    false,
                    true,
                    AttendanceSource.Teacher,
                    $"seed-{student.Id:N}",
                    true,
                    25));
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Test church, accounts, classes, lessons, mural, pastoral and rewards seeded");
    }
}
