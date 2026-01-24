namespace Panjab_HCB.DTOs;

public class KaryakartumDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Assignedtownid { get; set; }
    public string? Email { get; set; }
    public string? Mobilenumber { get; set; }
}

public class CreateKaryakartumDto
{
    public string Name { get; set; } = null!;
    public string? Assignedtownid { get; set; }
    public string? Email { get; set; }
    public string? Mobilenumber { get; set; }
}

public class UpdateKaryakartumDto
{
    public string Name { get; set; } = null!;
    public string? Assignedtownid { get; set; }
    public string? Email { get; set; }
    public string? Mobilenumber { get; set; }
}
