using ExpenseManagement.Core.LoanAggregate;
using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.UnitTests.Core.LoanAggregate;

public class LoanTests
{
    private static readonly Guid User = Guid.NewGuid();
    private static readonly Guid Wallet = Guid.NewGuid();
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    private static Loan OpenLoan(decimal amount = 100m)
        => Loan.Open(
            id: null, userId: User, walletId: Wallet, direction: LoanDirection.Lent,
            contact: "Mom", amount: Money.Create(amount), openedOn: Today);

    [Fact]
    public void Open_WithBlankContact_ShouldFail()
    {
        Action act = () => Loan.Open(
            id: null, userId: User, walletId: Wallet, direction: LoanDirection.Lent,
            contact: " ", amount: Money.Create(100m), openedOn: Today);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Open_WithNonPositiveAmount_ShouldFail()
    {
        Action act = () => Loan.Open(
            id: null, userId: User, walletId: Wallet, direction: LoanDirection.Lent,
            contact: "Mom", amount: Money.Create(0m), openedOn: Today);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Open_SetsOutstandingToAmount_AndNotSettled()
    {
        var loan = OpenLoan(100m);

        loan.Outstanding.Value.Should().Be(100m);
        loan.IsSettled.Should().BeFalse();
    }

    [Fact]
    public void AddRepayment_WhenExceedingOutstanding_ShouldFail()
    {
        var loan = OpenLoan(100m);

        Action act = () => loan.AddRepayment(Money.Create(150m), Today, Wallet);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AddRepayment_ReducesOutstanding_AndSettlesWhenFullyRepaid()
    {
        var loan = OpenLoan(100m);

        loan.AddRepayment(Money.Create(40m), Today, Wallet);
        loan.Outstanding.Value.Should().Be(60m);
        loan.IsSettled.Should().BeFalse();

        loan.AddRepayment(Money.Create(60m), Today, Wallet);
        loan.Outstanding.Value.Should().Be(0m);
        loan.IsSettled.Should().BeTrue();
    }
}
