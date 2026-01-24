namespace Panjab_HCB.Models;

/// <summary>
/// Represents the booking status of a family member
/// </summary>
public enum MemberBookingStatus
{
    /// <summary>
    /// Member has a confirmed booking
    /// </summary>
    Booked = 1,
    
    /// <summary>
    /// Member has not made any booking yet
    /// </summary>
    NotBooked = 2,
    
    /// <summary>
    /// Booking process has been started but not completed
    /// </summary>
    BookingInitiated = 3,
    
    /// <summary>
    /// Appointment date passed without booking
    /// </summary>
    DatePassedNotBooked = 4,
    
    /// <summary>
    /// Health card has been generated for the member
    /// </summary>
    HealthCardGenerated = 5
}
