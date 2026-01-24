namespace Panjab_HCB.DTOs;

public class FamilyDto
{
    public Guid Id { get; set; }
    public string Familyuid { get; set; } = null!;
    public string Familyheadname { get; set; } = null!;
    public string Contactnumber { get; set; } = null!;
    public Guid Townid { get; set; }
    public string Voterid { get; set; } = null!;
}

public class CreateFamilyDto
{
    public string Familyuid { get; set; } = null!;
    public string Familyheadname { get; set; } = null!;
    public string Contactnumber { get; set; } = null!;
    public Guid Townid { get; set; }
    public string Voterid { get; set; } = null!;
}

public class UpdateFamilyDto
{
    public string Familyuid { get; set; } = null!;
    public string Familyheadname { get; set; } = null!;
    public string Contactnumber { get; set; } = null!;
    public Guid Townid { get; set; }
    public string Voterid { get; set; } = null!;
}

// DTO for family with all members
public class FamilyWithMembersDto
{
    public Guid Id { get; set; }
    public string Familyuid { get; set; } = null!;
    public string Familyheadname { get; set; } = null!;
    public string Contactnumber { get; set; } = null!;
    public Guid Townid { get; set; }
    public string Voterid { get; set; } = null!;
    public List<FamilyMemberDetailDto> FamilyMembers { get; set; } = new();
}

// DTO for family member details in the family response
public class FamilyMemberDetailDto
{
    public Guid Id { get; set; }
    public string Familymemberuid { get; set; } = null!;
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

// DTO for family with members and booking details
public class FamilyWithMembersAndBookingsDto
{
    public Guid Id { get; set; }
    public string Familyuid { get; set; } = null!;
    public string Familyheadname { get; set; } = null!;
    public string Contactnumber { get; set; } = null!;
    public Guid Townid { get; set; }
    public string Voterid { get; set; } = null!;
    public List<FamilyMemberWithBookingDto> FamilyMembers { get; set; } = new();
}

// DTO for family member with booking details
public class FamilyMemberWithBookingDto
{
    public Guid Id { get; set; }
    public string Familymemberuid { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public int Age { get; set; }
    public string? Voterid { get; set; }
    public bool Isminor { get; set; }
    public bool Isfamilyhead { get; set; }
    public string? Contactnumber { get; set; }
    public int? Serialnumber { get; set; }
    public int? Memberbookingstatus { get; set; }
    public MemberBookingDetailsDto? BookingDetails { get; set; }
}

// DTO for booking details with karyakarta
public class MemberBookingDetailsDto
{
    public Guid BookingId { get; set; }
    public Guid Cscid { get; set; }
    public int Slotid { get; set; }
    public DateOnly Appointmentdate { get; set; }
    public string Bookingstatus { get; set; } = null!;
    public DateOnly Bookingdate { get; set; }
    public KaryakartaDetailsDto? KaryakartaDetails { get; set; }
}

// DTO for karyakarta details
public class KaryakartaDetailsDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Assignedtownid { get; set; }
}
