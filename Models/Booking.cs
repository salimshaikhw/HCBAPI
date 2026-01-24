using System;
using System.Collections.Generic;

namespace Panjab_HCB.Models;

public partial class Booking
{
    public Guid Id { get; set; }

    public string Familyuid { get; set; } = null!;

    public string Familymemberuid { get; set; } = null!;

    public Guid Cscid { get; set; }

    public Guid Townid { get; set; }

    public int Constituencynumber { get; set; }

    public int Slotid { get; set; }

    public DateOnly Appointmentdate { get; set; }

    public Guid Bookedby { get; set; }

    public string Bookingstatus { get; set; } = null!;

    public DateOnly Bookingdate { get; set; }

    public string? AcknowledgementNumber { get; set; }
}
