using ExpenseManagement.Core.TransferAggregate;
using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.UnitTests.Core.TransferAggregate;

public class TransferTests
{
    private static readonly Guid User = Guid.NewGuid();
    private static readonly Guid FromWallet = Guid.NewGuid();
    private static readonly Guid ToWallet = Guid.NewGuid();
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public void Create_WhenWalletsAreTheSame_ShouldFail()
    {
        Action act = () => Transfer.Create(
            id: null, userId: User, fromWalletId: FromWallet, toWalletId: FromWallet,
            amount: Money.Create(10m), fee: null, occurredOn: Today);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WhenAmountIsNotPositive_ShouldFail()
    {
        Action act = () => Transfer.Create(
            id: null, userId: User, fromWalletId: FromWallet, toWalletId: ToWallet,
            amount: Money.Create(0m), fee: null, occurredOn: Today);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Create_WhenFeeIsNegative_ShouldFail()
    {
        Action act = () => Transfer.Create(
            id: null, userId: User, fromWalletId: FromWallet, toWalletId: ToWallet,
            amount: Money.Create(10m), fee: Money.Create(-1m), occurredOn: Today);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Create_WithValidInput_SetsState()
    {
        var transfer = Transfer.Create(
            id: null, userId: User, fromWalletId: FromWallet, toWalletId: ToWallet,
            amount: Money.Create(10m), fee: Money.Create(1m), occurredOn: new DateOnly(2026, 1, 1));

        transfer.FromWalletId.Should().Be(FromWallet);
        transfer.ToWalletId.Should().Be(ToWallet);
        transfer.Amount.Value.Should().Be(10m);
        transfer.Fee!.Value.Should().Be(1m);
    }
}
