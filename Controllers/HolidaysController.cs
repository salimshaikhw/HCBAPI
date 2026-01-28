using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panjab_HCB.Data;
using Panjab_HCB.DTOs;
using Panjab_HCB.Models;

namespace Panjab_HCB.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class HolidaysController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HolidaysController> _logger;

    public HolidaysController(ApplicationDbContext context, ILogger<HolidaysController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Helper method to determine holiday type
    private string GetHolidayType(Holiday holiday)
    {
        if (holiday.Isglobal) return "Global";
        if (holiday.Slotid.HasValue) return "Slot";
        if (holiday.Cscid.HasValue) return "Center";
        if (holiday.Townid.HasValue) return "Town";
        return "Constituency";
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HolidayDto>>> GetHolidays()
    {
        _logger.LogInformation("Getting all holidays");
        var holidays = await _context.Holidays
            .Select(h => new HolidayDto
            {
                Id = h.Id,
                Cscid = h.Cscid,
                Townid = h.Townid,
                Constituencynumber = h.Constituencynumber,
                Slotid = h.Slotid,
                Holidaydate = h.Holidaydate,
                Description = h.Description,
                Isglobal = h.Isglobal,
                HolidayType = h.Isglobal ? "Global" : 
                             h.Slotid.HasValue ? "Slot" : 
                             h.Cscid.HasValue ? "Center" : 
                             h.Townid.HasValue ? "Town" : "Constituency"
            })
            .ToListAsync();
        return Ok(holidays);
    }

    // GET: api/Holidays/global
    [HttpGet("global")]
    public async Task<ActionResult<IEnumerable<HolidayDto>>> GetGlobalHolidays()
    {
        _logger.LogInformation("Getting global holidays");
        var holidays = await _context.Holidays
            .Where(h => h.Isglobal == true)
            .Select(h => new HolidayDto
            {
                Id = h.Id,
                Cscid = h.Cscid,
                Townid = h.Townid,
                Constituencynumber = h.Constituencynumber,
                Slotid = h.Slotid,
                Holidaydate = h.Holidaydate,
                Description = h.Description,
                Isglobal = h.Isglobal,
                HolidayType = "Global"
            })
            .ToListAsync();
        return Ok(holidays);
    }

    // GET: api/Holidays/center/{cscId}
    [HttpGet("center/{cscId}")]
    public async Task<ActionResult<IEnumerable<HolidayDto>>> GetCenterHolidays(Guid cscId)
    {
        _logger.LogInformation("Getting holidays for center: {CscId}", cscId);
        
        // Get global holidays + center-specific holidays
        var holidays = await _context.Holidays
            .Where(h => h.Isglobal == true || h.Cscid == cscId)
            .Select(h => new HolidayDto
            {
                Id = h.Id,
                Cscid = h.Cscid,
                Townid = h.Townid,
                Constituencynumber = h.Constituencynumber,
                Slotid = h.Slotid,
                Holidaydate = h.Holidaydate,
                Description = h.Description,
                Isglobal = h.Isglobal,
                HolidayType = h.Isglobal ? "Global" : 
                             h.Slotid.HasValue ? "Slot" : "Center"
            })
            .ToListAsync();
        return Ok(holidays);
    }

    // GET: api/Holidays/town/{townId}
    [HttpGet("town/{townId}")]
    public async Task<ActionResult<IEnumerable<HolidayDto>>> GetTownHolidays(Guid townId)
    {
        _logger.LogInformation("Getting holidays for town: {TownId}", townId);
        
        // Get global holidays + town-specific holidays
        var holidays = await _context.Holidays
            .Where(h => h.Isglobal == true || h.Townid == townId)
            .Select(h => new HolidayDto
            {
                Id = h.Id,
                Cscid = h.Cscid,
                Townid = h.Townid,
                Constituencynumber = h.Constituencynumber,
                Slotid = h.Slotid,
                Holidaydate = h.Holidaydate,
                Description = h.Description,
                Isglobal = h.Isglobal,
                HolidayType = h.Isglobal ? "Global" : "Town"
            })
            .ToListAsync();
        return Ok(holidays);
    }

    // GET: api/Holidays/slot/{slotId}
    [HttpGet("slot/{slotId}")]
    public async Task<ActionResult<IEnumerable<HolidayDto>>> GetSlotHolidays(int slotId)
    {
        _logger.LogInformation("Getting holidays for slot: {SlotId}", slotId);
        
        // Get global holidays + slot-specific holidays
        var holidays = await _context.Holidays
            .Where(h => h.Isglobal == true || h.Slotid == slotId)
            .Select(h => new HolidayDto
            {
                Id = h.Id,
                Cscid = h.Cscid,
                Townid = h.Townid,
                Constituencynumber = h.Constituencynumber,
                Slotid = h.Slotid,
                Holidaydate = h.Holidaydate,
                Description = h.Description,
                Isglobal = h.Isglobal,
                HolidayType = h.Isglobal ? "Global" : "Slot"
            })
            .ToListAsync();
        return Ok(holidays);
    }

    // GET: api/Holidays/check - Check if date is holiday for specific context
    [HttpGet("check")]
    public async Task<ActionResult<bool>> CheckIfHoliday(
        [FromQuery] DateOnly date,
        [FromQuery] Guid? cscId = null,
        [FromQuery] Guid? townId = null,
        [FromQuery] int? slotId = null)
    {
        _logger.LogInformation("Checking if {Date} is a holiday", date);
        
        var query = _context.Holidays.Where(h => h.Holidaydate == date);
        
        // Check if it's a global holiday
        var isGlobalHoliday = await query.AnyAsync(h => h.Isglobal == true);
        if (isGlobalHoliday)
        {
            return Ok(new { isHoliday = true, type = "Global" });
        }
        
        // Check slot-specific holiday
        if (slotId.HasValue)
        {
            var isSlotHoliday = await query.AnyAsync(h => h.Slotid == slotId);
            if (isSlotHoliday)
            {
                return Ok(new { isHoliday = true, type = "Slot" });
            }
        }
        
        // Check center-specific holiday
        if (cscId.HasValue)
        {
            var isCenterHoliday = await query.AnyAsync(h => h.Cscid == cscId);
            if (isCenterHoliday)
            {
                return Ok(new { isHoliday = true, type = "Center" });
            }
        }
        
        // Check town-specific holiday
        if (townId.HasValue)
        {
            var isTownHoliday = await query.AnyAsync(h => h.Townid == townId);
            if (isTownHoliday)
            {
                return Ok(new { isHoliday = true, type = "Town" });
            }
        }
        
        return Ok(new { isHoliday = false, type = (string?)null });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HolidayDto>> GetHoliday(int id)
    {
        _logger.LogInformation("Getting holiday with ID: {Id}", id);
        var holiday = await _context.Holidays.FindAsync(id);

        if (holiday == null)
        {
            _logger.LogWarning("Holiday with ID {Id} not found", id);
            throw new KeyNotFoundException($"Holiday with ID {id} not found");
        }

        var holidayDto = new HolidayDto
        {
            Id = holiday.Id,
            Cscid = holiday.Cscid,
            Townid = holiday.Townid,
            Constituencynumber = holiday.Constituencynumber,
            Slotid = holiday.Slotid,
            Holidaydate = holiday.Holidaydate,
            Description = holiday.Description,
            Isglobal = holiday.Isglobal,
            HolidayType = GetHolidayType(holiday)
        };
        return Ok(holidayDto);
    }

    [HttpPost]
    public async Task<ActionResult<HolidayDto>> CreateHoliday(CreateHolidayDto createDto)
    {
        _logger.LogInformation("Creating new holiday: {Description}", createDto.Description);
        
        // Validation: Global holidays shouldn't have specific IDs
        if (createDto.Isglobal && (createDto.Cscid.HasValue || createDto.Townid.HasValue || createDto.Slotid.HasValue))
        {
            return BadRequest("Global holidays cannot have center, town, or slot specific IDs");
        }
        
        var holiday = new Holiday
        {
            Cscid = createDto.Cscid,
            Townid = createDto.Townid,
            Constituencynumber = createDto.Constituencynumber,
            Slotid = createDto.Slotid,
            Holidaydate = createDto.Holidaydate,
            Description = createDto.Description,
            Isglobal = createDto.Isglobal
        };

        _context.Holidays.Add(holiday);
        await _context.SaveChangesAsync();

        var holidayDto = new HolidayDto
        {
            Id = holiday.Id,
            Cscid = holiday.Cscid,
            Townid = holiday.Townid,
            Constituencynumber = holiday.Constituencynumber,
            Slotid = holiday.Slotid,
            Holidaydate = holiday.Holidaydate,
            Description = holiday.Description,
            Isglobal = holiday.Isglobal,
            HolidayType = GetHolidayType(holiday)
        };
        return CreatedAtAction(nameof(GetHoliday), new { id = holiday.Id }, holidayDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHoliday(int id, UpdateHolidayDto updateDto)
    {
        _logger.LogInformation("Updating holiday with ID: {Id}", id);
        var holiday = await _context.Holidays.FindAsync(id);

        if (holiday == null)
        {
            _logger.LogWarning("Holiday with ID {Id} not found", id);
            throw new KeyNotFoundException($"Holiday with ID {id} not found");
        }

        // Validation
        if (updateDto.Isglobal && (updateDto.Cscid.HasValue || updateDto.Townid.HasValue || updateDto.Slotid.HasValue))
        {
            return BadRequest("Global holidays cannot have center, town, or slot specific IDs");
        }

        holiday.Cscid = updateDto.Cscid;
        holiday.Townid = updateDto.Townid;
        holiday.Constituencynumber = updateDto.Constituencynumber;
        holiday.Slotid = updateDto.Slotid;
        holiday.Holidaydate = updateDto.Holidaydate;
        holiday.Description = updateDto.Description;
        holiday.Isglobal = updateDto.Isglobal;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHoliday(int id)
    {
        _logger.LogInformation("Deleting holiday with ID: {Id}", id);
        var holiday = await _context.Holidays.FindAsync(id);

        if (holiday == null)
        {
            _logger.LogWarning("Holiday with ID {Id} not found", id);
            throw new KeyNotFoundException($"Holiday with ID {id} not found");
        }

        _context.Holidays.Remove(holiday);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
