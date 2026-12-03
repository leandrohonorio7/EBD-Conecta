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
}
