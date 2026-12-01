using System.Security.Cryptography.Pkcs;

namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag3_ValidierteProperties;

// ============================================================
// AUFTRAG 3 – ValidierteProperties (⭐⭐⭐ Erweitert | ~30 Min.)
// ============================================================

public static class PersonDemo
{
  public static void Start()
  {
    var p = new Person("Anna", 25, "anna@mail.ch");

    Console.WriteLine(p);

    try
    {
      var p1 = new Person("", 200, "keine-mail.ch");
    }
    catch (ArgumentException e)
    {
      Console.WriteLine(e);
    }
    // Bonus/Ausblick: Wann wären Equals() und GetHashCode() sinnvoll?
  }
}
