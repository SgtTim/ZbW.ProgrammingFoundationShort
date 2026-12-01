namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag1_BankAccount;

// ============================================================
// HILFSKLASSE: BankAccount
// ============================================================

public class BankAccount
{
  // TODO: Owner (string), Balance (decimal, private setter)
  // TODO: Konstruktor(string owner, decimal initialBalance = 0)
  // TODO: void Deposit(decimal amount) – Betrag > 0 prüfen
  // TODO: bool Withdraw(decimal amount) – false wenn nicht genug Guthaben
  // TODO: override ToString(): $"[{Owner}] Saldo: {Balance:F2} CHF"

  public string Owner { get; private set; } = "";
  public decimal Balance { get; private set; }

  public BankAccount(string owner, decimal initialBalance = 0)
  {
    if (initialBalance >= 0)
    {
      Owner = owner;
      Balance = initialBalance;
    }
  }

  public void Deposit(decimal amount)
  {
    if (amount > 0)
    {
      Balance += amount;
    }
  }

  public bool Withdraw(decimal amount)
  {
    if (amount > 0 && amount <= Balance)
    {
      Balance -= amount;
      return true;
    }
    else
    {
      return false;
    }
  }

  public override string ToString()
  {
    return $"[{Owner}] Saldo: {Balance:F2} CHF";
  }
}
