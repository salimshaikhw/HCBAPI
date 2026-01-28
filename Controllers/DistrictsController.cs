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
public class DistrictsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DistrictsController> _logger;

    public DistrictsController(ApplicationDbContext context, ILogger<DistrictsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DistrictDto>>> GetDistricts()
    {
        _logger.LogInformation("Getting all districts");
        var districts = await _context.Districts
            .Select(d => new DistrictDto { Id = d.Id, Name = d.Name, DistrictId = d.DistrictId, Zoneid = d.Zoneid })
            .ToListAsync();
        return Ok(districts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DistrictDto>> GetDistrict(Guid id)
    {
        _logger.LogInformation("Getting district with ID: {Id}", id);
        var district = await _context.Districts.FindAsync(id);

        if (district == null)
        {
            _logger.LogWarning("District with ID {Id} not found", id);
            throw new KeyNotFoundException($"District with ID {id} not found");
        }

        var districtDto = new DistrictDto { Id = district.Id, Name = district.Name, DistrictId = district.DistrictId, Zoneid = district.Zoneid };
        return Ok(districtDto);
    }

    [HttpPost]
    public async Task<ActionResult<DistrictDto>> CreateDistrict(CreateDistrictDto createDto)
    {
        _logger.LogInformation("Creating new district: {Name}", createDto.Name);
        
        // Get current district count to generate district_id
        var currentDistrictCount = await _context.Districts.CountAsync();
        var districtId = (currentDistrictCount + 1).ToString("D2");
        
        var district = new District
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name,
            DistrictId = createDto.DistrictId ?? districtId,
            Zoneid = createDto.Zoneid
        };

        _context.Districts.Add(district);
        await _context.SaveChangesAsync();

        var districtDto = new DistrictDto { Id = district.Id, Name = district.Name, DistrictId = district.DistrictId, Zoneid = district.Zoneid };
        return CreatedAtAction(nameof(GetDistrict), new { id = district.Id }, districtDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDistrict(Guid id, UpdateDistrictDto updateDto)
    {
        _logger.LogInformation("Updating district with ID: {Id}", id);
        var district = await _context.Districts.FindAsync(id);

        if (district == null)
        {
            _logger.LogWarning("District with ID {Id} not found", id);
            throw new KeyNotFoundException($"District with ID {id} not found");
        }

        district.Name = updateDto.Name;
        district.DistrictId = updateDto.DistrictId;
        district.Zoneid = updateDto.Zoneid;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDistrict(Guid id)
    {
        _logger.LogInformation("Deleting district with ID: {Id}", id);
        var district = await _context.Districts.FindAsync(id);

        if (district == null)
        {
            _logger.LogWarning("District with ID {Id} not found", id);
            throw new KeyNotFoundException($"District with ID {id} not found");
        }

        _context.Districts.Remove(district);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("by-zone/{zoneId}")]
    public async Task<ActionResult<IEnumerable<DistrictDto>>> GetDistrictsByZoneId(Guid zoneId)
    {
        _logger.LogInformation("Getting districts for zone ID: {ZoneId}", zoneId);
        var districts = await _context.Districts
            .Where(d => d.Zoneid == zoneId)
            .Select(d => new DistrictDto { Id = d.Id, Name = d.Name, Zoneid = d.Zoneid })
            .ToListAsync();

        if (!districts.Any())
        {
            _logger.LogWarning("No districts found for zone ID: {ZoneId}", zoneId);
            return NotFound($"No districts found for zone ID: {zoneId}");
        }

        return Ok(districts);
    }

    [HttpGet("by-zone-name/{zoneName}")]
    public async Task<ActionResult<IEnumerable<DistrictDto>>> GetDistrictsByZoneName(string zoneName)
    {
        _logger.LogInformation("Getting districts for zone name: {ZoneName}", zoneName);
        var districts = await _context.Districts
            .Include(d => d.Zone)
            .Where(d => d.Zone != null && d.Zone.Name.ToLower() == zoneName.ToLower())
            .Select(d => new DistrictDto { Id = d.Id, Name = d.Name, Zoneid = d.Zoneid })
            .ToListAsync();

        if (!districts.Any())
        {
            _logger.LogWarning("No districts found for zone name: {ZoneName}", zoneName);
            return NotFound($"No districts found for zone name: {zoneName}");
        }

        return Ok(districts);
    }
}
