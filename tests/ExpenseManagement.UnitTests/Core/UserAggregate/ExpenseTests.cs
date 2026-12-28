using ExpenseManagement.Core.UserAggregate;
using ExpenseManagement.Core.ValueObjects;
using ExpenseManagement.UnitTests.Core.UserAggregate.TestUtils.Users;
using ExpenseManagement.UnitTests.Core.UserAggregate.TestUtils.Wallets;

namespace ExpenseManagement.UnitTests.Core.UserAggregate;

public class ExpenseTests
{
    // The 2 decimal places rule now lives on Money (see MoneyTests). This covers the
    // expense-specific rule: an expense amount must be greater than zero.
    [Fact]
    public void LogExpense_WhenAmountIsNegativeOrZero_ShouldFail()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet(id: null);
        var user = UserFactory.CreateUser(id: null, wallets: [wallet]);

        // Act
        Action logExpenseZeroAmountAction = () =>
            user.LogExpense(amount: Money.Create(0m), walletId: wallet.Id);
        Action logExpenseNegativeAmountAction = () =>
            user.LogExpense(amount: Money.Create(-1m), walletId: wallet.Id);

        // Assert
        logExpenseZeroAmountAction.Should()
            .Throw<ArgumentOutOfRangeException>(
                because: "amount.must.be.greater.than.zero");
        logExpenseNegativeAmountAction.Should()
            .Throw<ArgumentOutOfRangeException>(
                because: "amount.must.be.greater.than.zero");
    }
}
