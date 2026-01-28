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
public class KaryakartaController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<KaryakartaController> _logger;

    public KaryakartaController(ApplicationDbContext context, ILogger<KaryakartaController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<KaryakartumDto>>> GetKaryakarta()
    {
        _logger.LogInformation("Getting all karyakarta");
        
        // First, get raw entities to debug
        var rawKaryakarta = await _context.Karyakarta.ToListAsync();
        _logger.LogInformation("Retrieved {Count} karyakarta records from database", rawKaryakarta.Count);
        
        if (rawKaryakarta.Any())
        {
            var firstRecord = rawKaryakarta.First();
            _logger.LogInformation("First record - Email: {Email}, MobileNumber: {MobileNumber}", 
                firstRecord.Email ?? "NULL", 
                firstRecord.Mobilenumber ?? "NULL");
        }
        
        var karyakarta = rawKaryakarta
            .Select(k => new KaryakartumDto
            {
                Id = k.Id,
                Name = k.Name,
                Assignedtownid = k.Assignedtownid,
                Email = k.Email,
                Mobilenumber = k.Mobilenumber
            })
            .ToList();
        
        return Ok(karyakarta);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<KaryakartumDto>> GetKaryakartum(Guid id)
    {
        _logger.LogInformation("Getting karyakartum with ID: {Id}", id);
        var karyakartum = await _context.Karyakarta.FindAsync(id);

        if (karyakartum == null)
        {
            _logger.LogWarning("Karyakartum with ID {Id} not found", id);
            throw new KeyNotFoundException($"Karyakartum with ID {id} not found");
        }

        var karyakartumDto = new KaryakartumDto
        {
            Id = karyakartum.Id,
            Name = karyakartum.Name,
            Assignedtownid = karyakartum.Assignedtownid,
            Email = karyakartum.Email,
            Mobilenumber = karyakartum.Mobilenumber
        };
        return Ok(karyakartumDto);
    }

    [HttpPost]
    public async Task<ActionResult<KaryakartumDto>> CreateKaryakartum(CreateKaryakartumDto createDto)
    {
        _logger.LogInformation("Creating new karyakartum: {Name}", createDto.Name);
        var karyakartum = new Karyakartum
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name,
            Assignedtownid = createDto.Assignedtownid,
            Email = createDto.Email,
            Mobilenumber = createDto.Mobilenumber
        };

        _context.Karyakarta.Add(karyakartum);
        await _context.SaveChangesAsync();

        var karyakartumDto = new KaryakartumDto
        {
            Id = karyakartum.Id,
            Name = karyakartum.Name,
            Assignedtownid = karyakartum.Assignedtownid,
            Email = karyakartum.Email,
            Mobilenumber = karyakartum.Mobilenumber
        };
        return CreatedAtAction(nameof(GetKaryakartum), new { id = karyakartum.Id }, karyakartumDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateKaryakartum(Guid id, UpdateKaryakartumDto updateDto)
    {
        _logger.LogInformation("Updating karyakartum with ID: {Id}", id);
        var karyakartum = await _context.Karyakarta.FindAsync(id);

        if (karyakartum == null)
        {
            _logger.LogWarning("Karyakartum with ID {Id} not found", id);
            throw new KeyNotFoundException($"Karyakartum with ID {id} not found");
        }

        karyakartum.Name = updateDto.Name;
        karyakartum.Assignedtownid = updateDto.Assignedtownid;
        karyakartum.Email = updateDto.Email;
        karyakartum.Mobilenumber = updateDto.Mobilenumber;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteKaryakartum(Guid id)
    {
        _logger.LogInformation("Deleting karyakartum with ID: {Id}", id);
        var karyakartum = await _context.Karyakarta.FindAsync(id);

        if (karyakartum == null)
        {
            _logger.LogWarning("Karyakartum with ID {Id} not found", id);
            throw new KeyNotFoundException($"Karyakartum with ID {id} not found");
        }

        _context.Karyakarta.Remove(karyakartum);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("GetTownsByKaryakarta")]
    public async Task<ActionResult<IEnumerable<TownDto>>> GetTownsByKaryakarta([FromQuery] string email, [FromQuery] int constituencyNumber)
    {
        _logger.LogInformation("Getting towns for karyakarta with email: {Email} and constituency: {ConstituencyNumber}", email, constituencyNumber);

        var karyakarta = await _context.Karyakarta
            .Select(k => new KaryakartumDto
            {
                Id = k.Id,
                Name = k.Name,
                Assignedtownid = k.Assignedtownid,
                Email = k.Email,
                Mobilenumber = k.Mobilenumber
            })
            .ToListAsync();


        // Find karyakarta by email
        var karyakartum = await _context.Karyakarta
            .FirstOrDefaultAsync(k => k.Email == email);

        List<TownDto> totolTowns;


        // Karyakarta not found - return all towns for the constituency
        _logger.LogInformation("Karyakartum with email {Email} not found, returning all towns for constituency: {ConstituencyNumber}", email, constituencyNumber);
        totolTowns = await _context.Towns
                .Where(t => t.Constituencynumber == constituencyNumber)
                  .Where(t =>
            _context.TownCscMappings.Any(tcm =>
                tcm.Townid == t.Id &&
                _context.Centers.Any(c => c.Id == tcm.Cscid && c.is_active)
            )
        )
                .Select(t => new TownDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Constituencynumber = t.Constituencynumber,
                    Blocknumber = t.Blocknumber
                })
                .ToListAsync();
        /*
        // Check if AssignedTownId is empty or null
        if(karyakarta != null && !string.IsNullOrWhiteSpace(karyakartum.Assignedtownid))
        {
            // Parse comma-separated GUIDs
            var townIds = karyakartum.Assignedtownid
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(id => id.Trim())
                .Where(id => Guid.TryParse(id, out _))
                .Select(id => Guid.Parse(id))
                .ToList();

            _logger.LogInformation("AssignedTownId contains {Count} town IDs", townIds.Count);

            // Get towns by IDs and constituency number
          var towns = await _context.Towns
                .Where(t => townIds.Contains(t.Id) && t.Constituencynumber == constituencyNumber)
                .Select(t => new TownDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Constituencynumber = t.Constituencynumber,
                    Blocknumber = t.Blocknumber
                })
                .ToListAsync();

            totolTowns.InsertRange(0,towns);
        }
        */
        _logger.LogInformation("Found {Count} towns", totolTowns.Count);
        return Ok(totolTowns);
    }
}
