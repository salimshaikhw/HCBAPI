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
public class FamilymembersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<FamilymembersController> _logger;

    public FamilymembersController(ApplicationDbContext context, ILogger<FamilymembersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FamilymemberDto>>> GetFamilymembers()
    {
        _logger.LogInformation("Getting all family members");
        var familymembers = await _context.Familymembers
            .Select(f => new FamilymemberDto
            {
                Id = f.Id,
                Familymemberuid = f.Familymemberuid,
                Familyuid = f.Familyuid,
                Name = f.Name,
                Gender = f.Gender,
                Age = f.Age,
                Voterid = f.Voterid,
                Isminor = f.Isminor,
                Isfamilyhead = f.Isfamilyhead,
                Contactnumber = f.Contactnumber,
                Serialnumber = f.Serialnumber,
                Memberbookingstatus = f.Memberbookingstatus
            })
            .ToListAsync();
        return Ok(familymembers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FamilymemberDto>> GetFamilymember(Guid id)
    {
        _logger.LogInformation("Getting family member with ID: {Id}", id);
        var familymember = await _context.Familymembers.FindAsync(id);

        if (familymember == null)
        {
            _logger.LogWarning("Family member with ID {Id} not found", id);
            throw new KeyNotFoundException($"Family member with ID {id} not found");
        }

        var familymemberDto = new FamilymemberDto
        {
            Id = familymember.Id,
            Familymemberuid = familymember.Familymemberuid,
            Familyuid = familymember.Familyuid,
            Name = familymember.Name,
            Gender = familymember.Gender,
            Age = familymember.Age,
            Voterid = familymember.Voterid,
            Isminor = familymember.Isminor,
            Isfamilyhead = familymember.Isfamilyhead,
            Contactnumber = familymember.Contactnumber,
            Serialnumber = familymember.Serialnumber,
            Memberbookingstatus = familymember.Memberbookingstatus
        };
        return Ok(familymemberDto);
    }

    [HttpGet("family-by-voter/{voterId}")]
    public async Task<ActionResult<IEnumerable<FamilymemberDto>>> GetFamilyMembersByVoterId(string voterId)
    {
        _logger.LogInformation("Getting all family members for family of voter ID: {VoterId}", voterId);
        
        // First, find the family member with this voter ID
        var familymember = await _context.Familymembers
            .FirstOrDefaultAsync(f => f.Voterid == voterId);

        if (familymember == null)
        {
            _logger.LogWarning("Family member with Voter ID {VoterId} not found", voterId);
            return Ok(new List<FamilymemberDto>());
        }

        // Get all family members with the same family UID
        var familyMembers = await _context.Familymembers
            .Where(f => f.Familyuid == familymember.Familyuid)
            .Select(f => new FamilymemberDto
            {
                Id = f.Id,
                Familymemberuid = f.Familymemberuid,
                Familyuid = f.Familyuid,
                Name = f.Name,
                Gender = f.Gender,
                Age = f.Age,
                Voterid = f.Voterid,
                Isminor = f.Isminor,
                Isfamilyhead = f.Isfamilyhead,
                Contactnumber = f.Contactnumber,
                Serialnumber = f.Serialnumber,
                Memberbookingstatus = f.Memberbookingstatus
            })
            .ToListAsync();

        return Ok(familyMembers);
    }

    [HttpPost]
    public async Task<ActionResult<FamilymemberDto>> CreateFamilymember(CreateFamilymemberDto createDto)
    {
        _logger.LogInformation("Creating new family member: {Name}", createDto.Name);
        var familymember = new Familymember
        {
            Id = Guid.NewGuid(),
            Familymemberuid = createDto.Familymemberuid,
            Familyuid = createDto.Familyuid,
            Name = createDto.Name,
            Gender = createDto.Gender,
            Age = createDto.Age,
            Voterid = createDto.Voterid,
            Isminor = createDto.Isminor,
            Isfamilyhead = createDto.Isfamilyhead,
            Contactnumber = createDto.Contactnumber,
            Serialnumber = createDto.Serialnumber,
            Memberbookingstatus = createDto.Memberbookingstatus
        };

        _context.Familymembers.Add(familymember);
        await _context.SaveChangesAsync();

        var familymemberDto = new FamilymemberDto
        {
            Id = familymember.Id,
            Familymemberuid = familymember.Familymemberuid,
            Familyuid = familymember.Familyuid,
            Name = familymember.Name,
            Gender = familymember.Gender,
            Age = familymember.Age,
            Voterid = familymember.Voterid,
            Isminor = familymember.Isminor,
            Isfamilyhead = familymember.Isfamilyhead,
            Contactnumber = familymember.Contactnumber,
            Serialnumber = familymember.Serialnumber,
            Memberbookingstatus = familymember.Memberbookingstatus
        };
        return CreatedAtAction(nameof(GetFamilymember), new { id = familymember.Id }, familymemberDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateFamilymember(Guid id, UpdateFamilymemberDto updateDto)
    {
        _logger.LogInformation("Updating family member with ID: {Id}", id);
        var familymember = await _context.Familymembers.FindAsync(id);

        if (familymember == null)
        {
            _logger.LogWarning("Family member with ID {Id} not found", id);
            throw new KeyNotFoundException($"Family member with ID {id} not found");
        }

        familymember.Familymemberuid = updateDto.Familymemberuid;
        familymember.Familyuid = updateDto.Familyuid;
        familymember.Name = updateDto.Name;
        familymember.Gender = updateDto.Gender;
        familymember.Age = updateDto.Age;
        familymember.Voterid = updateDto.Voterid;
        familymember.Isminor = updateDto.Isminor;
        familymember.Isfamilyhead = updateDto.Isfamilyhead;
        familymember.Contactnumber = updateDto.Contactnumber;
        familymember.Serialnumber = updateDto.Serialnumber;
        familymember.Memberbookingstatus = updateDto.Memberbookingstatus;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("update-booking-status/{familyMemberUid}")]
    public async Task<IActionResult> UpdateMemberBookingStatus(string familyMemberUid, [FromBody] MemberBookingStatus bookingStatus)
    {
        _logger.LogInformation("Updating booking status for family member UID: {FamilyMemberUid} to {Status}", familyMemberUid, bookingStatus);
        
        var familymember = await _context.Familymembers
            .FirstOrDefaultAsync(f => f.Familymemberuid == familyMemberUid);

        if (familymember == null)
        {
            _logger.LogWarning("Family member with UID {FamilyMemberUid} not found", familyMemberUid);
            return NotFound($"Family member with UID {familyMemberUid} not found");
        }

        familymember.Memberbookingstatus = (int)bookingStatus;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFamilymember(Guid id)
    {
        _logger.LogInformation("Deleting family member with ID: {Id}", id);
        var familymember = await _context.Familymembers.FindAsync(id);

        if (familymember == null)
        {
            _logger.LogWarning("Family member with ID {Id} not found", id);
            throw new KeyNotFoundException($"Family member with ID {id} not found");
        }

        _context.Familymembers.Remove(familymember);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("by-family/{familyUid}")]
    public async Task<ActionResult<IEnumerable<FamilymemberDto>>> GetFamilymembersByFamilyUid(string familyUid)
    {
        _logger.LogInformation("Getting all family members for family UID: {FamilyUid}", familyUid);
        
        var familyMembers = await _context.Familymembers
            .Where(f => f.Familyuid == familyUid)
            .Select(f => new FamilymemberDto
            {
                Id = f.Id,
                Familymemberuid = f.Familymemberuid,
                Familyuid = f.Familyuid,
                Name = f.Name,
                Gender = f.Gender,
                Age = f.Age,
                Voterid = f.Voterid,
                Isminor = f.Isminor,
                Isfamilyhead = f.Isfamilyhead,
                Contactnumber = f.Contactnumber,
                Serialnumber = f.Serialnumber,
                Memberbookingstatus = f.Memberbookingstatus
            })
            .ToListAsync();

        if (!familyMembers.Any())
        {
            _logger.LogWarning("No family members found for family UID: {FamilyUid}", familyUid);
            return NotFound($"No family members found for family UID: {familyUid}");
        }

        return Ok(familyMembers);
    }

    [HttpGet("by-member-uid/{familyMemberUid}")]
    public async Task<ActionResult<FamilymemberDto>> GetFamilymemberByMemberUid(string familyMemberUid)
    {
        _logger.LogInformation("Getting family member with UID: {FamilyMemberUid}", familyMemberUid);
        
        var familymember = await _context.Familymembers
            .FirstOrDefaultAsync(f => f.Familymemberuid == familyMemberUid);

        if (familymember == null)
        {
            _logger.LogWarning("Family member with UID {FamilyMemberUid} not found", familyMemberUid);
            return NotFound($"Family member with UID {familyMemberUid} not found");
        }

        var familymemberDto = new FamilymemberDto
        {
            Id = familymember.Id,
            Familymemberuid = familymember.Familymemberuid,
            Familyuid = familymember.Familyuid,
            Name = familymember.Name,
            Gender = familymember.Gender,
            Age = familymember.Age,
            Voterid = familymember.Voterid,
            Isminor = familymember.Isminor,
            Isfamilyhead = familymember.Isfamilyhead,
            Contactnumber = familymember.Contactnumber,
            Serialnumber = familymember.Serialnumber,
            Memberbookingstatus = familymember.Memberbookingstatus
        };

        return Ok(familymemberDto);
    }
}
