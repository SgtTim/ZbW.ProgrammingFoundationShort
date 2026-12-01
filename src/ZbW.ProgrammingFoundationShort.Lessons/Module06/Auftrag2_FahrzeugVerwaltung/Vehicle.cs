namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag2_FahrzeugVerwaltung;

// ============================================================
// KLASSE Vehicle – von dir zu schreiben
//
//   - Properties Make, Model (string), Year (int), Price (decimal)
//   - Konstruktor, der alle vier Properties setzt
//   - Property Age (nur get): DateTime.Now.Year - Year
//   - Methode string Description(): z. B. "2020 VW Golf – 18500.00 CHF (Alter: 6 Jahre)"
// ============================================================

public class Vehicle
{
  private string _marke { get; }
  private string _modell { get; }
  private int _jahr { get; }
  public decimal _price { get; }
  private int _age { get; }

  public Vehicle(string marke, string modell, int year, decimal price)
  {
    if (price <= 0)
    {
      return;
    }
    _marke = marke;
    _modell = modell;
    _jahr = year;
    _price = price;
  }

  public int Age => DateTime.Now.Year - _jahr;

  public string Description()
  {
    return $"{_marke} {_modell} - {_price:F2} CHF (Alter: {Age} Jahre)";
  }
}
