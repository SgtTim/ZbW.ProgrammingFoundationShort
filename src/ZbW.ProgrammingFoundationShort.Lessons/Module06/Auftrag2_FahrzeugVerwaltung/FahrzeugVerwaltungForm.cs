namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag2_FahrzeugVerwaltung;

// ============================================================
// AUFTRAG 2 – FahrzeugVerwaltung (⭐⭐ Mittel | ~30 Min.)
//
// Verwaltet Fahrzeuge mit einer Klasse Vehicle.
//
// Anforderungen:
//   - Vehicle.cs: Klasse mit Make/Model/Year/Price/Age/Description
//   - TxtMake/Model/Year/Price + CmdHinzufuegen
//   - LstFahrzeuge: alle Fahrzeuge anzeigen
//   - CmdGuenstigstes: günstigstes Fahrzeug in LblErgebnis anzeigen
// ============================================================

public partial class FahrzeugVerwaltungForm : Form
{
  private List<Vehicle> _fahrzeuge = new();

  public FahrzeugVerwaltungForm()
  {
    InitializeComponent();
  }

  private void CmdHinzufuegen_Click(object sender, EventArgs e)
  {
    if (!int.TryParse(TxtYear.Text, out int year))
    {
      MessageBox.Show("Ungültige Eingabe in Jahr", "Error");
      return;
    }
    if (!decimal.TryParse(TxtPrice.Text, out decimal price))
    {
      MessageBox.Show("Ungültige Eingabe in Preis", "Error");
      return;
    }
    string marke = TxtMake.Text;
    string model = TxtModel.Text;

    Vehicle vehicle = new Vehicle(marke, model, year, price);

    _fahrzeuge.Add(vehicle);

    LstFahrzeuge.Items.Clear();
    foreach (var fahrzeug in _fahrzeuge)
    {
      LstFahrzeuge.Items.Add(fahrzeug.Description());
    }
  }

  private void CmdGuenstigstes_Click(object sender, EventArgs e)
  {
    if (_fahrzeuge.Count == 0)
    {
      MessageBox.Show("Die Liste ist leer", "Warnung");
      return;
    }

    Vehicle guenstigstesFahrzeug = _fahrzeuge[0];
    foreach (var fahrzeug in _fahrzeuge)
    {
      if (fahrzeug._price < guenstigstesFahrzeug._price)
      {
        guenstigstesFahrzeug = fahrzeug;
      }
    }

    LblErgebnis.Text = guenstigstesFahrzeug.Description();
  }
}
