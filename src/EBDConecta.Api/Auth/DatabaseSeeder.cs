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
    public static readonly Guid StudentUserId = Guid.Parse("a8d2f2fe-9aa8-4be9-8901-8a7644f9d301");

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var church = await db.Churches.SingleOrDefaultAsync(x => x.Id == ChurchId, cancellationToken);
        if (church is null)
        {
            church = new Church("Igreja Central", "igreja-central", "EBD-4829");
            typeof(Church).GetProperty(nameof(Church.Id))?.SetValue(church, ChurchId);
            db.Churches.Add(church);
            await db.SaveChangesAsync(cancellationToken);
        }

        var testAccounts = new[]
        {
            new
            {
                Id = Guid.Parse("c821d7d7-43c8-49a7-a435-20f3a3a0d101"),
                Name = "Administrador EBD",
                Email = "admin@ebdconecta.local",
                Password = "EBD@Admin2026!",
                Role = MembershipRole.Admin
            },
            new
            {
                Id = Guid.Parse("9f0eaed4-0e15-4cb0-a3bb-5bc09bbd9c02"),
                Name = "Maria Professora",
                Email = "professor@ebdconecta.local",
                Password = "EBD@Prof2026!",
                Role = MembershipRole.Teacher
            },
            new
            {
                Id = StudentUserId,
                Name = "Lucas Silva",
                Email = "lucas@ebdconecta.local",
                Password = "EBD@Aluno2026!",
                Role = MembershipRole.Student
            }
        };

        foreach (var account in testAccounts)
        {
            var user = await db.Users.SingleOrDefaultAsync(x => x.Id == account.Id || x.Email == account.Email, cancellationToken);
            if (user is null)
            {
                user = new User(account.Name, account.Email, passwordHasher.Hash(account.Password));
                typeof(User).GetProperty(nameof(User.Id))?.SetValue(user, account.Id);
                db.Users.Add(user);
                await db.SaveChangesAsync(cancellationToken);
            }

            var membership = await db.ChurchMemberships
                .SingleOrDefaultAsync(x => x.ChurchId == ChurchId && x.UserId == user.Id, cancellationToken);

            if (membership is null)
            {
                db.ChurchMemberships.Add(new ChurchMembership(ChurchId, user.Id, account.Role));
            }
        }

        var students = await db.Students.Where(x => x.ChurchId == ChurchId).ToListAsync(cancellationToken);
        if (!students.Any(x => x.UserId == StudentUserId))
        {
            db.Students.Add(new Student(ChurchId, "Lucas Silva", StudentUserId, false));
        }

        if (!await db.ChurchClasses.AnyAsync(x => x.ChurchId == ChurchId && x.Name == "Turma Jovens", cancellationToken))
        {
            db.ChurchClasses.Add(new ChurchClass(ChurchId, "Turma Jovens", "Jovens", "Fé na prática"));
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Test accounts and default church seeded");
    }
}
