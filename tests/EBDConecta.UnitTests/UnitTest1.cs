using EBDConecta.Domain.Entities;
using FluentAssertions;

namespace EBDConecta.UnitTests;

public class DomainRulesTests
{
    [Fact]
    public void StudentXpBalance_ShouldAddPoints()
    {
        var balance = new StudentXpBalance(Guid.NewGuid(), Guid.NewGuid());

        balance.Add(30);

        balance.Balance.Should().Be(30);
    }

    [Fact]
    public void StudentXpBalance_ShouldRejectNegativeBalance()
    {
        var balance = new StudentXpBalance(Guid.NewGuid(), Guid.NewGuid());

        Action action = () => balance.Add(-10);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Attendance_ShouldPreserveClientOperationId()
    {
        var clientOperationId = Guid.NewGuid().ToString();

        var attendance = new Attendance(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            true, true, false, true, AttendanceSource.OfflineSync, clientOperationId);

        attendance.ClientOperationId.Should().Be(clientOperationId);
        attendance.Present.Should().BeTrue();
        attendance.IsOnTime.Should().BeTrue();
    }

    [Fact]
    public void Reward_ShouldConsumeStockOnce()
    {
        var reward = new Reward(Guid.NewGuid(), "Escolher louvor", null, 150, 2);

        reward.ConsumeStock();

        reward.Stock.Should().Be(1);
    }

    [Fact]
    public void Reward_ShouldRejectStockConsumptionAtZero()
    {
        var reward = new Reward(Guid.NewGuid(), "Livro", null, 300, 0);

        Action action = () => reward.ConsumeStock();

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void XpLedger_ShouldRequireIdempotencyKey()
    {
        Action action = () => new XpLedger(
            Guid.NewGuid(), Guid.NewGuid(), XpEventType.Attendance, 20,
            Guid.NewGuid(), string.Empty);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void PrayerReaction_ShouldAllowChangingReactionType()
    {
        var reaction = new PrayerReaction(Guid.NewGuid(), Guid.NewGuid(), PrayerReactionType.Like);

        reaction.ChangeType(PrayerReactionType.Praying);

        reaction.Type.Should().Be(PrayerReactionType.Praying);
        reaction.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void PrayerPost_ShouldPreserveAnonymousContentMode()
    {
        var post = new PrayerPost(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            PrayerKind.Prayer,
            "Pedido privado",
            true);

        post.IsAnonymous.Should().BeTrue();
        post.Text.Should().Be("Pedido privado");
    }

    [Fact]
    public void MembershipRole_ShouldIncludePastor()
    {
        MembershipRole.Pastor.ToString().Should().Be("Pastor");
    }

    [Fact]
    public void MembershipRole_ShouldIncludeSuperintendente()
    {
        MembershipRole.Superintendente.ToString().Should().Be("Superintendente");
    }

    [Fact]
    public void Church_ShouldUpdateAdministrativeDetails()
    {
        var church = new Church("Igreja antiga", "igreja-antiga", "CODIGO");

        church.UpdateDetails("Igreja Nova", "igreja-nova", "NOVO-CODIGO");

        church.Name.Should().Be("Igreja Nova");
        church.Slug.Should().Be("igreja-nova");
        church.InviteCode.Should().Be("NOVO-CODIGO");
    }

    [Fact]
    public void User_ShouldBeActivatedAndDeactivated()
    {
        var user = new User("Leandro", "leandro@test.local", "hash");

        user.Deactivate();
        user.IsActive.Should().BeFalse();
        user.Activate();
        user.IsActive.Should().BeTrue();
    }
}
