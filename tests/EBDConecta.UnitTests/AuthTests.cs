using EBDConecta.Api.Auth;
using FluentAssertions;

namespace EBDConecta.UnitTests;

public sealed class AuthTests
{
    [Fact]
    public void PasswordHasher_ShouldVerifyCorrectPassword()
    {
        var hasher = new PasswordHasher();

        var hash = hasher.Hash("SenhaSegura123!");

        hasher.Verify("SenhaSegura123!", hash).Should().BeTrue();
        hasher.Verify("senha-incorreta", hash).Should().BeFalse();
    }

    [Fact]
    public void PasswordHasher_ShouldRejectNullPassword()
    {
        var hasher = new PasswordHasher();

        Action action = () => hasher.Hash(" ");

        action.Should().Throw<ArgumentException>();
    }
}
