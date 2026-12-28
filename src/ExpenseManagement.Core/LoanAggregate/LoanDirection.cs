namespace ExpenseManagement.Core.LoanAggregate;

public enum LoanDirection
{
  /// <summary>Money came in and is owed back (you borrowed it).</summary>
  Borrowed,

  /// <summary>Money went out and is owed to you (you lent it).</summary>
  Lent
}
