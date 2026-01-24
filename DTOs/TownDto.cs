namespace Panjab_HCB.DTOs;

public class TownDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
    public int Blocknumber { get; set; }
}

public class CreateTownDto
{
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
    public int Blocknumber { get; set; }
}

public class UpdateTownDto
{
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
    public int Blocknumber { get; set; }
}
