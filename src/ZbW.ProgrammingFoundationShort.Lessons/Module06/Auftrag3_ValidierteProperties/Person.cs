namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag3_ValidierteProperties;

// ============================================================
// HILFSKLASSE: Person mit validierenden Properties
// ============================================================

public class Person
{
  private string _name = "";
  private int _age;
  private string _email = "";

  public string Name
  {
    get => _name;
    set
    {
      if (String.IsNullOrEmpty(value))
      {
        throw new ArgumentException("Name is null oder leer!");
      }
      _name = value;
    }
  }
  
  public int Age
  {
    get => _age;
    set
    {
      if (value < 0 || value > 120)
      {
        throw new ArgumentOutOfRangeException("Alter muss grösser 0 und kleiner 120 sein.");
      }
      _age = value;
    }
  }

  public string Email
  {
    get => _email;
    set
    {
      if (!value.Contains("@"))
      {
        throw new ArgumentException("Email muss ein @ beinhalten!");
      }
      _email = value;
    }
  }

  public Person(string name, int age, string email)
  {
    Name = name;
    Age = age;
    Email = email;
  }

  public override string ToString()
  {
    return $"{Name}, {Age} Jahre, {Email}";
  }
}
