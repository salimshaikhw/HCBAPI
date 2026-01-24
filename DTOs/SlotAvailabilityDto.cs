namespace Panjab_HCB.DTOs;

// Request to get slot availability
public class SlotAvailabilityRequestDto
{
    public Guid Cscid { get; set; }
    public DateOnly Appointmentdate { get; set; }
}

// Response with all slot availability information
public class SlotAvailabilityResponseDto
{
    public Guid Cscid { get; set; }
    public string CenterName { get; set; } = null!;
    public DateOnly Appointmentdate { get; set; }
    public int TotalSlotsAvailable { get; set; }
    public int TotalCapacity { get; set; }
    public int TotalBooked { get; set; }
    public int TotalRemaining { get; set; }
    public List<SlotDetailDto> Slots { get; set; } = new();
}

// Individual slot details with availability
public class SlotDetailDto
{
    public int SlotId { get; set; }
    public string? SlotName { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string TimeRange { get; set; } = null!; // e.g., "09:00 AM - 10:00 AM"
    public int MaxCount { get; set; }
    public int BookedCount { get; set; }
    public int RemainingCount { get; set; }
    public decimal UtilizationPercentage { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsActive { get; set; }
    public string Status { get; set; } = null!; // "Available", "Full", "Limited", "Inactive"
}
