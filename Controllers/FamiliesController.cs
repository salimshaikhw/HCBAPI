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
public class FamiliesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<FamiliesController> _logger;

    public FamiliesController(ApplicationDbContext context, ILogger<FamiliesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FamilyDto>>> GetFamilies()
    {
        _logger.LogInformation("Getting all families");
        var families = await _context.Families
            .Select(f => new FamilyDto
            {
                Id = f.Id,
                Familyuid = f.Familyuid,
                Familyheadname = f.Familyheadname,
                Contactnumber = f.Contactnumber,
                Townid = f.Townid,
                Voterid = f.Voterid
            })
            .ToListAsync();
        return Ok(families);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FamilyDto>> GetFamily(Guid id)
    {
        _logger.LogInformation("Getting family with ID: {Id}", id);
        var family = await _context.Families.FindAsync(id);

        if (family == null)
        {
            _logger.LogWarning("Family with ID {Id} not found", id);
            throw new KeyNotFoundException($"Family with ID {id} not found");
        }

        var familyDto = new FamilyDto
        {
            Id = family.Id,
            Familyuid = family.Familyuid,
            Familyheadname = family.Familyheadname,
            Contactnumber = family.Contactnumber,
            Townid = family.Townid,
            Voterid = family.Voterid
        };
        return Ok(familyDto);
    }

    [HttpPost]
    public async Task<ActionResult<FamilyDto>> CreateFamily(CreateFamilyDto createDto)
    {
        _logger.LogInformation("Creating new family: {Familyuid}", createDto.Familyuid);
        var family = new Family
        {
            Id = Guid.NewGuid(),
            Familyuid = createDto.Familyuid,
            Familyheadname = createDto.Familyheadname,
            Contactnumber = createDto.Contactnumber,
            Townid = createDto.Townid,
            Voterid = createDto.Voterid
        };

        _context.Families.Add(family);
        await _context.SaveChangesAsync();

        var familyDto = new FamilyDto
        {
            Id = family.Id,
            Familyuid = family.Familyuid,
            Familyheadname = family.Familyheadname,
            Contactnumber = family.Contactnumber,
            Townid = family.Townid,
            Voterid = family.Voterid
        };
        return CreatedAtAction(nameof(GetFamily), new { id = family.Id }, familyDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateFamily(Guid id, UpdateFamilyDto updateDto)
    {
        _logger.LogInformation("Updating family with ID: {Id}", id);
        var family = await _context.Families.FindAsync(id);

        if (family == null)
        {
            _logger.LogWarning("Family with ID {Id} not found", id);
            throw new KeyNotFoundException($"Family with ID {id} not found");
        }

        family.Familyuid = updateDto.Familyuid;
        family.Familyheadname = updateDto.Familyheadname;
        family.Contactnumber = updateDto.Contactnumber;
        family.Townid = updateDto.Townid;
        family.Voterid = updateDto.Voterid;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFamily(Guid id)
    {
        _logger.LogInformation("Deleting family with ID: {Id}", id);
        var family = await _context.Families.FindAsync(id);

        if (family == null)
        {
            _logger.LogWarning("Family with ID {Id} not found", id);
            throw new KeyNotFoundException($"Family with ID {id} not found");
        }

        _context.Families.Remove(family);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("with-members")]
    public async Task<ActionResult<IEnumerable<FamilyWithMembersDto>>> GetAllFamiliesWithMembers()
    {
        _logger.LogInformation("Getting all families with their members");
        
        var families = await _context.Families
            .Select(f => new FamilyWithMembersDto
            {
                Id = f.Id,
                Familyuid = f.Familyuid,
                Familyheadname = f.Familyheadname,
                Contactnumber = f.Contactnumber,
                Townid = f.Townid,
                Voterid = f.Voterid,
                FamilyMembers = _context.Familymembers
                    .Where(fm => fm.Familyuid == f.Familyuid)
                    .Select(fm => new FamilyMemberDetailDto
                    {
                        Id = fm.Id,
                        Familymemberuid = fm.Familymemberuid,
                        Name = fm.Name,
                        Gender = fm.Gender,
                        Age = fm.Age,
                        Voterid = fm.Voterid,
                        Isminor = fm.Isminor,
                        Isfamilyhead = fm.Isfamilyhead,
                        Contactnumber = fm.Contactnumber,
                        Serialnumber = fm.Serialnumber,
                        Memberbookingstatus = fm.Memberbookingstatus
                    })
                    .OrderBy(fm => fm.Serialnumber)
                    .ToList()
            })
            .ToListAsync();
        
        _logger.LogInformation("Retrieved {Count} families with members", families.Count);
        return Ok(families);
    }

    [HttpGet("with-members-and-bookings")]
    public async Task<ActionResult<IEnumerable<FamilyWithMembersAndBookingsDto>>> GetAllFamiliesWithMembersAndBookings()
    {
        _logger.LogInformation("Getting all families with members and booking details");
        
        var families = await _context.Families.ToListAsync();
        var familyMembers = await _context.Familymembers.ToListAsync();
        var bookings = await _context.Bookings.ToListAsync();
        var karyakartas = await _context.Karyakarta.ToListAsync();
        
        var result = families.Select(f => new FamilyWithMembersAndBookingsDto
        {
            Id = f.Id,
            Familyuid = f.Familyuid,
            Familyheadname = f.Familyheadname,
            Contactnumber = f.Contactnumber,
            Townid = f.Townid,
            Voterid = f.Voterid,
            FamilyMembers = familyMembers
                .Where(fm => fm.Familyuid == f.Familyuid)
                .Select(fm => 
                {
                    var memberBooking = bookings.FirstOrDefault(b => b.Familymemberuid == fm.Familymemberuid);
                    MemberBookingDetailsDto? bookingDetails = null;
                    
                    if (memberBooking != null)
                    {
                        var karyakarta = karyakartas.FirstOrDefault(k => k.Id == memberBooking.Bookedby);
                        bookingDetails = new MemberBookingDetailsDto
                        {
                            BookingId = memberBooking.Id,
                            Cscid = memberBooking.Cscid,
                            Slotid = memberBooking.Slotid,
                            Appointmentdate = memberBooking.Appointmentdate,
                            Bookingstatus = memberBooking.Bookingstatus,
                            Bookingdate = memberBooking.Bookingdate,
                            KaryakartaDetails = karyakarta != null ? new KaryakartaDetailsDto
                            {
                                Id = karyakarta.Id,
                                Name = karyakarta.Name,
                                Assignedtownid = karyakarta.Assignedtownid
                            } : null
                        };
                    }
                    
                    return new FamilyMemberWithBookingDto
                    {
                        Id = fm.Id,
                        Familymemberuid = fm.Familymemberuid,
                        Name = fm.Name,
                        Gender = fm.Gender,
                        Age = fm.Age,
                        Voterid = fm.Voterid,
                        Isminor = fm.Isminor,
                        Isfamilyhead = fm.Isfamilyhead,
                        Contactnumber = fm.Contactnumber,
                        Serialnumber = fm.Serialnumber,
                        Memberbookingstatus = fm.Memberbookingstatus,
                        BookingDetails = bookingDetails
                    };
                })
                .OrderBy(fm => fm.Serialnumber)
                .ToList()
        }).ToList();
        
        _logger.LogInformation("Retrieved {Count} families with members and bookings", result.Count);
        return Ok(result);
    }

   
    [HttpGet("by-uid/{familyUid}")]
    public async Task<ActionResult<FamilyWithMembersAndBookingsDto>> GetFamilyMembersByUid(string familyUid, [FromQuery] string? memberUid = null)
    {
        _logger.LogInformation("Getting family members with details for family UID: {FamilyUid}, Member UID: {MemberUid}", familyUid, memberUid);
        
        var family = await _context.Families
            .FirstOrDefaultAsync(f => f.Familyuid == familyUid);
        
        if (family == null)
        {
            _logger.LogWarning("Family with UID {FamilyUid} not found", familyUid);
            throw new KeyNotFoundException($"Family with UID {familyUid} not found");
        }
        
        var familyMembersQuery = _context.Familymembers
            .Where(fm => fm.Familyuid == familyUid);
        
        // If memberUid is provided, filter for that specific member
        if (!string.IsNullOrEmpty(memberUid))
        {
            familyMembersQuery = familyMembersQuery.Where(fm => fm.Familymemberuid == memberUid);
        }
        
        var familyMembers = await familyMembersQuery.ToListAsync();
        
        if (!string.IsNullOrEmpty(memberUid) && !familyMembers.Any())
        {
            _logger.LogWarning("Member with UID {MemberUid} not found in family {FamilyUid}", memberUid, familyUid);
            throw new KeyNotFoundException($"Member with UID {memberUid} not found in family {familyUid}");
        }
        
        var memberUids = familyMembers.Select(fm => fm.Familymemberuid).ToList();
        var bookings = await _context.Bookings
            .Where(b => memberUids.Contains(b.Familymemberuid))
            .ToListAsync();
        
        var bookedByIds = bookings.Select(b => b.Bookedby).Distinct().ToList();
        var karyakartas = await _context.Karyakarta
            .Where(k => bookedByIds.Contains(k.Id))
            .ToListAsync();
        
        var result = new FamilyWithMembersAndBookingsDto
        {
            Id = family.Id,
            Familyuid = family.Familyuid,
            Familyheadname = family.Familyheadname,
            Contactnumber = family.Contactnumber,
            Townid = family.Townid,
            Voterid = family.Voterid,
            FamilyMembers = familyMembers
                .Select(fm => 
                {
                    var memberBooking = bookings.FirstOrDefault(b => b.Familymemberuid == fm.Familymemberuid);
                    MemberBookingDetailsDto? bookingDetails = null;
                    
                    if (memberBooking != null)
                    {
                        var karyakarta = karyakartas.FirstOrDefault(k => k.Id == memberBooking.Bookedby);
                        bookingDetails = new MemberBookingDetailsDto
                        {
                            BookingId = memberBooking.Id,
                            Cscid = memberBooking.Cscid,
                            Slotid = memberBooking.Slotid,
                            Appointmentdate = memberBooking.Appointmentdate,
                            Bookingstatus = memberBooking.Bookingstatus,
                            Bookingdate = memberBooking.Bookingdate,
                            KaryakartaDetails = karyakarta != null ? new KaryakartaDetailsDto
                            {
                                Id = karyakarta.Id,
                                Name = karyakarta.Name,
                                Assignedtownid = karyakarta.Assignedtownid
                            } : null
                        };
                    }
                    
                    return new FamilyMemberWithBookingDto
                    {
                        Id = fm.Id,
                        Familymemberuid = fm.Familymemberuid,
                        Name = fm.Name,
                        Gender = fm.Gender,
                        Age = fm.Age,
                        Voterid = fm.Voterid,
                        Isminor = fm.Isminor,
                        Isfamilyhead = fm.Isfamilyhead,
                        Contactnumber = fm.Contactnumber,
                        Serialnumber = fm.Serialnumber,
                        Memberbookingstatus = fm.Memberbookingstatus,
                        BookingDetails = bookingDetails
                    };
                })
                .OrderBy(fm => fm.Serialnumber)
                .ToList()
        };
        
        _logger.LogInformation("Retrieved {Count} members for family UID: {FamilyUid}", result.FamilyMembers.Count, familyUid);
        return Ok(result);
    }
}
