namespace ExpenseManagement.Core.UserAggregate;

public class Wallet
{
    public Guid Id { get; }
    public string Name { get; }

    private Wallet(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public static Wallet CreateWallet(Guid? id, string name)
    {
        Guard.Against.NullOrWhiteSpace(name);
        return new Wallet(id ?? Guid.NewGuid(), name);
    }
}
