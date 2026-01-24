namespace Panjab_HCB.DTOs;

public class BookingDto
{
    public Guid Id { get; set; }
    public string Familyuid { get; set; } = null!;
    public string Familymemberuid { get; set; } = null!;
    public Guid Cscid { get; set; }
    public Guid Townid { get; set; }
    public int Constituencynumber { get; set; }
    public int Slotid { get; set; }
    public DateOnly Appointmentdate { get; set; }
    public Guid? Bookedby { get; set; }
    public string Bookingstatus { get; set; } = null!;
    public DateOnly Bookingdate { get; set; }
    public string? AcknowledgementNumber { get; set; }
}

public class CreateBookingDto
{
    public string Familyuid { get; set; } = null!;
    public string Familymemberuid { get; set; } = null!;
    public Guid Cscid { get; set; }
    public Guid Townid { get; set; }
    public int Constituencynumber { get; set; }
    public int Slotid { get; set; }
    public DateOnly Appointmentdate { get; set; }
    public Guid? Bookedby { get; set; }
    public string Bookingstatus { get; set; } = null!;
    public DateOnly Bookingdate { get; set; }
    public string? AcknowledgementNumber { get; set; }
}

public class UpdateBookingDto
{
    public string Familyuid { get; set; } = null!;
    public string Familymemberuid { get; set; } = null!;
    public Guid Cscid { get; set; }
    public Guid Townid { get; set; }
    public int Constituencynumber { get; set; }
    public int Slotid { get; set; }
    public DateOnly Appointmentdate { get; set; }
    public Guid? Bookedby { get; set; }
    public string Bookingstatus { get; set; } = null!;
    public DateOnly Bookingdate { get; set; }    public string? AcknowledgementNumber { get; set; }}

// DTO for family member in booking request
public class BookingFamilyMemberDto
{
    public string Name { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public int Age { get; set; }
    public string? Voterid { get; set; }
    public bool Isminor { get; set; }
    public bool Isfamilyhead { get; set; }
    public string? Contactnumber { get; set; }
    public int? Serialnumber { get; set; }
}

// Request DTO for creating family booking
public class CreateFamilyBookingRequestDto
{
    // Family Head Details
    public string Familyheadname { get; set; } = null!;
    public string FamilyContactnumber { get; set; } = null!;
    public string FamilyheadVoterid { get; set; } = null!;
    
    // Constituency Details
    public Guid Townid { get; set; }
    public int Constituencynumber { get; set; }
    public Guid Cscid { get; set; }
    
    // Booking Details
    public int Slotid { get; set; }
    public DateOnly Appointmentdate { get; set; }
    public Guid? Bookedby { get; set; }
    
    // Karyakarta Details
    public string KaryakartaName { get; set; } = null!;
    public string? Email { get; set; }
    public string? Mobilenumber { get; set; }
    
    // Family Members (including family head)
    public List<BookingFamilyMemberDto> FamilyMembers { get; set; } = new();
}

// Response DTO for family booking
public class FamilyBookingResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public FamilyBookingDetailsDto? Data { get; set; }
    public List<string> Errors { get; set; } = new();
}

// Details of created family booking
public class FamilyBookingDetailsDto
{
    public Guid FamilyId { get; set; }
    public string Familyuid { get; set; } = null!;
    public string Familyheadname { get; set; } = null!;
    public string Contactnumber { get; set; } = null!;
    public Guid Townid { get; set; }
    public int MembersCount { get; set; }
    public Guid KaryakartaId { get; set; }
    public string KaryakartaName { get; set; } = null!;
    public bool IsFirstBookingInTown { get; set; }
    public List<BookingMemberDetailsDto> BookedMembers { get; set; } = new();
}

// Details of each booked member
public class BookingMemberDetailsDto
{
    public Guid BookingId { get; set; }
    public Guid FamilymemberId { get; set; }
    public string Familymemberuid { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public int Age { get; set; }
    public string? Voterid { get; set; }
    public bool Isminor { get; set; }
    public bool Isfamilyhead { get; set; }
    public int? Serialnumber { get; set; }
    public int Slotid { get; set; }
    public DateOnly Appointmentdate { get; set; }
    public string Bookingstatus { get; set; } = null!;
}

// Request DTO for rebooking - simplified
public class RebookingRequestDto
{
    public string Familyuid { get; set; } = null!;
    public List<string> Familymemberuids { get; set; } = new(); // Empty list = rebook all family members
    
    // Optional - if provided, update these values; otherwise use existing booking details
    public Guid? Cscid { get; set; }
    public int? Slotid { get; set; }
    public DateOnly? Appointmentdate { get; set; }
    public string? KaryakartaName { get; set; }
}

// Response DTO for rebooking
public class RebookingResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public RebookingDetailsDto? Data { get; set; }
    public List<string> Errors { get; set; } = new();
}

// Details of rebooking
public class RebookingDetailsDto
{
    public string Familyuid { get; set; } = null!;
    public string Familyheadname { get; set; } = null!;
    public int RebookedMembersCount { get; set; }
    public List<RebookedMemberDto> RebookedMembers { get; set; } = new();
}

// Details of each rebooked member
public class RebookedMemberDto
{
    public Guid NewBookingId { get; set; }
    public Guid? OldBookingId { get; set; }
    public string Familymemberuid { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Slotid { get; set; }
    public DateOnly Appointmentdate { get; set; }
    public string PreviousStatus { get; set; } = null!;
    public string NewStatus { get; set; } = null!;
}
