using ExpenseManagement.Core.UserAggregate;
using Constants = ExpenseManagement.UnitTests.Core.UserAggregate.TestConstants.Constants;

namespace ExpenseManagement.UnitTests.Core.UserAggregate.TestUtils.Wallets;

public static class WalletFactory
{
    public static Wallet CreateWallet(Guid? id, string? name = null)
    {
        return Wallet.CreateWallet(id ?? Constants.Wallet.Id, name ?? Constants.Wallet.Name);
    }
}
