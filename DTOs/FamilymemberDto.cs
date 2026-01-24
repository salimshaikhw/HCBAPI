namespace Panjab_HCB.DTOs;

public class FamilymemberDto
{
    public Guid Id { get; set; }
    public string Familymemberuid { get; set; } = null!;
    public string Familyuid { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public int Age { get; set; }
    public string? Voterid { get; set; }
    public bool Isminor { get; set; }
    public bool Isfamilyhead { get; set; }
    public string? Contactnumber { get; set; }
    public int? Serialnumber { get; set; }
    public int? Memberbookingstatus { get; set; }
}

public class CreateFamilymemberDto
{
    public string Familymemberuid { get; set; } = null!;
    public string Familyuid { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public int Age { get; set; }
    public string? Voterid { get; set; }
    public bool Isminor { get; set; }
    public bool Isfamilyhead { get; set; }
    public string? Contactnumber { get; set; }
    public int? Serialnumber { get; set; }
    public int? Memberbookingstatus { get; set; }
}

public class UpdateFamilymemberDto
{
    public string Familymemberuid { get; set; } = null!;
    public string Familyuid { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public int Age { get; set; }
    public string? Voterid { get; set; }
    public bool Isminor { get; set; }
    public bool Isfamilyhead { get; set; }
    public string? Contactnumber { get; set; }
    public int? Serialnumber { get; set; }
    public int? Memberbookingstatus { get; set; }
}
