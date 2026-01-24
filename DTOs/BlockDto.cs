namespace Panjab_HCB.DTOs;

public class BlockDto
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
}

public class CreateBlockDto
{
    public int Number { get; set; }
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
}

public class UpdateBlockDto
{
    public int Number { get; set; }
    public string Name { get; set; } = null!;
    public int Constituencynumber { get; set; }
}
