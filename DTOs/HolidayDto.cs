namespace Panjab_HCB.DTOs;

public class HolidayDto
{
    public int Id { get; set; }
    public Guid? Cscid { get; set; }
    public Guid? Townid { get; set; }
    public int? Constituencynumber { get; set; }
    public int? Slotid { get; set; }
    public DateOnly Holidaydate { get; set; }
    public string Description { get; set; } = null!;
    public bool Isglobal { get; set; }
    public string HolidayType { get; set; } = null!;  // "Global", "Center", "Town", "Slot"
}

public class CreateHolidayDto
{
    public Guid? Cscid { get; set; }
    public Guid? Townid { get; set; }
    public int? Constituencynumber { get; set; }
    public int? Slotid { get; set; }
    public DateOnly Holidaydate { get; set; }
    public string Description { get; set; } = null!;
    public bool Isglobal { get; set; }
}

public class UpdateHolidayDto
{
    public Guid? Cscid { get; set; }
    public Guid? Townid { get; set; }
    public int? Constituencynumber { get; set; }
    public int? Slotid { get; set; }
    public DateOnly Holidaydate { get; set; }
    public string Description { get; set; } = null!;
    public bool Isglobal { get; set; }
}
