namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag1_BankAccount;

// ============================================================
// AUFTRAG 1 – BankAccount (⭐ Einfach | ~15 Min.)
//
// Erstelle eine BankAccount-Klasse und teste sie.
//
// Anforderungen:
//   - BankAccount.cs: Owner, Balance, Deposit, Withdraw, ToString
//   - Konstruktor mit optionalem initialBalance = 0
//   - 2 Objekte erstellen, Methoden aufrufen
//   - Kontostand nach Transaktionen anzeigen
// ============================================================

public static class BankAccountDemo
{
  public static void Start()
  {
    var konto1 = new BankAccount("Anna", 1000m);
    var konto2 = new BankAccount("Bob");

    Console.WriteLine($"Versuche Geld zu deponieren...");
    konto1.Deposit(200m);
    Console.WriteLine(konto1.ToString());

    Console.WriteLine($"Versuche Geld abzuheben...");
    bool erfolg1 = konto1.Withdraw(1500m); // soll false zurückgeben
    Console.WriteLine($"Ergebnis Withdraw: {erfolg1}");
    Console.WriteLine(konto1.ToString());

    Console.WriteLine($"Versuche Geld zu deponieren...");
    konto2.Deposit(200m);
    Console.WriteLine(konto2.ToString());

    Console.WriteLine($"Versuche Geld abzuheben...");
    bool erfolg2 = konto2.Withdraw(100m); // soll false zurückgeben
    Console.WriteLine($"Ergebnis Withdraw: {erfolg2}");
    Console.WriteLine(konto2.ToString());
  }
}
