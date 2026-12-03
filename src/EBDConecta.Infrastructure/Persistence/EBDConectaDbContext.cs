using EBDConecta.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EBDConecta.Infrastructure.Persistence;

public sealed class EBDConectaDbContext(DbContextOptions<EBDConectaDbContext> options) : DbContext(options)
{
    public DbSet<Church> Churches => Set<Church>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ChurchMembership> ChurchMemberships => Set<ChurchMembership>();
    public DbSet<ChurchClass> ChurchClasses => Set<ChurchClass>();
    public DbSet<ClassEnrollment> ClassEnrollments => Set<ClassEnrollment>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonChallenge> LessonChallenges => Set<LessonChallenge>();
    public DbSet<ChallengeAcceptance> ChallengeAcceptances => Set<ChallengeAcceptance>();
    public DbSet<QrAttendanceSession> QrAttendanceSessions => Set<QrAttendanceSession>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<XpLedger> XpLedgers => Set<XpLedger>();
    public DbSet<StudentXpBalance> StudentXpBalances => Set<StudentXpBalance>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Pill> Pills => Set<Pill>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
    public DbSet<QuizAnswer> QuizAnswers => Set<QuizAnswer>();
    public DbSet<PrayerPost> PrayerPosts => Set<PrayerPost>();
    public DbSet<PrayerReaction> PrayerReactions => Set<PrayerReaction>();
    public DbSet<StudentDoubt> StudentDoubts => Set<StudentDoubt>();
    public DbSet<FamilyMembership> FamilyMemberships => Set<FamilyMembership>();
    public DbSet<PastoralFollowUp> PastoralFollowUps => Set<PastoralFollowUp>();
    public DbSet<Reward> Rewards => Set<Reward>();
    public DbSet<RewardRedemption> RewardRedemptions => Set<RewardRedemption>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("ebd");

        ConfigureChurches(modelBuilder);
        ConfigureUsers(modelBuilder);
        ConfigureTenantEntities(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    private static void ConfigureChurches(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Church>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Slug).HasMaxLength(160).IsRequired();
            entity.Property(x => x.InviteCode).HasMaxLength(32).IsRequired();
            entity.Property(x => x.PrimaryColor).HasMaxLength(16).IsRequired();
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.HasIndex(x => x.InviteCode).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DisplayName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).HasMaxLength(512).IsRequired();
            entity.Property(x => x.FamilyId).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasIndex(x => x.UserId);
        });
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChurchMembership>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ChurchId, x.UserId }).IsUnique();
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DisplayName).HasMaxLength(160).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.DisplayName });
        });

        modelBuilder.Entity<ChurchClass>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.Name });
        });

        modelBuilder.Entity<ClassEnrollment>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ChurchId, x.ClassId, x.StudentId }).IsUnique();
        });
    }

    private static void ConfigureTenantEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.BibleReference).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Summary).HasMaxLength(8000).IsRequired();
            entity.Property(x => x.PracticalChallenge).HasMaxLength(4000).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.LessonDate });
        });

        modelBuilder.Entity<LessonChallenge>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.LessonId });
        });

        modelBuilder.Entity<ChallengeAcceptance>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ChurchId, x.StudentId, x.LessonChallengeId }).IsUnique();
        });

        modelBuilder.Entity<QrAttendanceSession>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).HasMaxLength(512).IsRequired();
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasIndex(x => new { x.ChurchId, x.ClassId, x.ExpiresAt });
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ClientOperationId).HasMaxLength(100);
            entity.HasIndex(x => new { x.ChurchId, x.LessonId, x.StudentId }).IsUnique();
            entity.HasIndex(x => new { x.ChurchId, x.ClassId, x.RecordedAt });
        });

        modelBuilder.Entity<XpLedger>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.IdempotencyKey).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.IdempotencyKey }).IsUnique();
            entity.HasIndex(x => new { x.ChurchId, x.StudentId, x.CreatedAt });
        });

        modelBuilder.Entity<Pill>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Content).HasMaxLength(8000).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.PublishDate });
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.LessonId });
        });

        modelBuilder.Entity<QuizAttempt>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AttemptId).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.AttemptId }).IsUnique();
            entity.HasIndex(x => new { x.ChurchId, x.StudentId, x.SubmittedAt });
        });

        modelBuilder.Entity<QuizAnswer>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.AttemptId, x.QuestionId }).IsUnique();
        });

        modelBuilder.Entity<QuizQuestion>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Prompt).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.OptionsJson).HasColumnType("jsonb").IsRequired();
            entity.Property(x => x.Feedback).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.BibleReference).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => new { x.QuizId, x.Position }).IsUnique();
        });

        modelBuilder.Entity<PrayerPost>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Text).HasMaxLength(2000).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.ClassId, x.CreatedAt });
        });

        modelBuilder.Entity<PrayerReaction>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PostId, x.UserId }).IsUnique();
            entity.HasIndex(x => new { x.PostId, x.Type });
        });

        modelBuilder.Entity<StudentDoubt>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Text).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.TeacherResponse).HasMaxLength(2000);
            entity.HasIndex(x => new { x.ChurchId, x.ClassId, x.AnsweredAt });
        });

        modelBuilder.Entity<FamilyMembership>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ChurchId, x.ResponsibleUserId, x.StudentId }).IsUnique();
            entity.HasIndex(x => new { x.ChurchId, x.ResponsibleUserId, x.Status });
        });

        modelBuilder.Entity<PastoralFollowUp>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Notes).HasMaxLength(4000);
            entity.Property(x => x.WhatsAppLink).HasMaxLength(2000);
            entity.HasIndex(x => new { x.ChurchId, x.ClassId, x.Status });
            entity.HasIndex(x => new { x.ChurchId, x.StudentId, x.DoubtId }).IsUnique();
        });

        modelBuilder.Entity<Reward>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.HasIndex(x => new { x.ChurchId, x.Name });
        });

        modelBuilder.Entity<RewardRedemption>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => new { x.ChurchId, x.StudentId, x.RequestedAt });
        });

        modelBuilder.Entity<StudentXpBalance>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ChurchId, x.StudentId }).IsUnique();
        });

    }
}
