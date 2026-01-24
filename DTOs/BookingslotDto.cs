using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Panjab_HCB.DTOs;

public class BookingslotDto
{
    public int Id { get; set; }
    
    public string? Name { get; set; }
    
    [Required(ErrorMessage = "Start time is required")]
    [JsonPropertyName("startTime")]
    public string StartTime 
    { 
        get => _startTime.ToString(@"hh\:mm\:ss");
        set => _startTime = TimeSpan.Parse(value);
    }
    
    [Required(ErrorMessage = "End time is required")]
    [JsonPropertyName("endTime")]
    public string EndTime 
    { 
        get => _endTime.ToString(@"hh\:mm\:ss");
        set => _endTime = TimeSpan.Parse(value);
    }
    
    [Required(ErrorMessage = "Max count is required")]
    public int MaxCount { get; set; }
    
    public bool? IsActive { get; set; }
    
    // Internal TimeSpan properties for conversion
    [JsonIgnore]
    private TimeSpan _startTime;
    
    [JsonIgnore]
    private TimeSpan _endTime;
    
    // Properties to use with the model
    [JsonIgnore]
    public TimeSpan StartTimeValue => _startTime;
    
    [JsonIgnore]
    public TimeSpan EndTimeValue => _endTime;
}
