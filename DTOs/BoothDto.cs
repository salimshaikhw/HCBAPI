namespace Panjab_HCB.DTOs;

public class BoothDto
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
    public int Blocknumber { get; set; }
    
    public string DisplayName => Number > 0 ? $"{Number} - {Name}" : Name;
}

public class CreateBoothDto
{
    public int Number { get; set; }
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
    public int Blocknumber { get; set; }
}

public class UpdateBoothDto
{
    public int Number { get; set; }
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
    public int Blocknumber { get; set; }
}
