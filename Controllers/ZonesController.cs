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
public class ZonesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ZonesController> _logger;

    public ZonesController(ApplicationDbContext context, ILogger<ZonesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ZoneDto>>> GetZones()
    {
        _logger.LogInformation("Getting all zones");
        var zones = await _context.Zones
            .Select(z => new ZoneDto
            {
                Id = z.Id,
                Name = z.Name,
            })
            .ToListAsync();
        return Ok(zones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ZoneDto>> GetZone(Guid id)
    {
        _logger.LogInformation("Getting zone with ID: {Id}", id);
        var zone = await _context.Zones.FindAsync(id);

        if (zone == null)
        {
            _logger.LogWarning("Zone with ID {Id} not found", id);
            throw new KeyNotFoundException($"Zone with ID {id} not found");
        }

        var zoneDto = new ZoneDto
        {
            Id = zone.Id,
            Name = zone.Name,
        };
        return Ok(zoneDto);
    }

    [HttpPost]
    public async Task<ActionResult<ZoneDto>> CreateZone(CreateZoneDto createDto)
    {
        _logger.LogInformation("Creating new zone: {Name}", createDto.Name);
        var zone = new Zone
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name,
        };

        _context.Zones.Add(zone);
        await _context.SaveChangesAsync();

        var zoneDto = new ZoneDto
        {
            Id = zone.Id,
            Name = zone.Name,
        };
        return CreatedAtAction(nameof(GetZone), new { id = zone.Id }, zoneDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateZone(Guid id, UpdateZoneDto updateDto)
    {
        _logger.LogInformation("Updating zone with ID: {Id}", id);
        var zone = await _context.Zones.FindAsync(id);

        if (zone == null)
        {
            _logger.LogWarning("Zone with ID {Id} not found", id);
            throw new KeyNotFoundException($"Zone with ID {id} not found");
        }

        zone.Name = updateDto.Name;
        

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteZone(Guid id)
    {
        _logger.LogInformation("Deleting zone with ID: {Id}", id);
        var zone = await _context.Zones.FindAsync(id);

        if (zone == null)
        {
            _logger.LogWarning("Zone with ID {Id} not found", id);
            throw new KeyNotFoundException($"Zone with ID {id} not found");
        }

        _context.Zones.Remove(zone);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
