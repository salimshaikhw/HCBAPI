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
public class ConstituenciesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ConstituenciesController> _logger;

    public ConstituenciesController(ApplicationDbContext context, ILogger<ConstituenciesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConstituencyDto>>> GetConstituencies()
    {
        _logger.LogInformation("Getting all constituencies");
        var constituencies = await _context.Constituencies
            .Select(c => new ConstituencyDto
            {
                Id = c.Id,
                Name = c.Name,
                Number = c.Number,
                Zoneid = c.Zoneid,
                Districtid = c.Districtid
            })
            .ToListAsync();
        return Ok(constituencies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ConstituencyDto>> GetConstituency(Guid id)
    {
        _logger.LogInformation("Getting constituency with ID: {Id}", id);
        var constituency = await _context.Constituencies.FindAsync(id);

        if (constituency == null)
        {
            _logger.LogWarning("Constituency with ID {Id} not found", id);
            throw new KeyNotFoundException($"Constituency with ID {id} not found");
        }

        var constituencyDto = new ConstituencyDto
        {
            Id = constituency.Id,
            Name = constituency.Name,
            Number = constituency.Number,
            Zoneid = constituency.Zoneid,
            Districtid = constituency.Districtid
        };
        return Ok(constituencyDto);
    }

    [HttpPost]
    public async Task<ActionResult<ConstituencyDto>> CreateConstituency(CreateConstituencyDto createDto)
    {
        _logger.LogInformation("Creating new constituency: {Name}", createDto.Name);
        var constituency = new Constituency
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name,
            Number = createDto.Number,
            Zoneid = createDto.Zoneid,
            Districtid = createDto.Districtid
        };

        _context.Constituencies.Add(constituency);
        await _context.SaveChangesAsync();

        var constituencyDto = new ConstituencyDto
        {
            Id = constituency.Id,
            Name = constituency.Name,
            Number = constituency.Number,
            Zoneid = constituency.Zoneid,
            Districtid = constituency.Districtid
        };
        return CreatedAtAction(nameof(GetConstituency), new { id = constituency.Id }, constituencyDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateConstituency(Guid id, UpdateConstituencyDto updateDto)
    {
        _logger.LogInformation("Updating constituency with ID: {Id}", id);
        var constituency = await _context.Constituencies.FindAsync(id);

        if (constituency == null)
        {
            _logger.LogWarning("Constituency with ID {Id} not found", id);
            throw new KeyNotFoundException($"Constituency with ID {id} not found");
        }

        constituency.Name = updateDto.Name;
        constituency.Number = updateDto.Number;
        constituency.Zoneid = updateDto.Zoneid;
        constituency.Districtid = updateDto.Districtid;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteConstituency(Guid id)
    {
        _logger.LogInformation("Deleting constituency with ID: {Id}", id);
        var constituency = await _context.Constituencies.FindAsync(id);

        if (constituency == null)
        {
            _logger.LogWarning("Constituency with ID {Id} not found", id);
            throw new KeyNotFoundException($"Constituency with ID {id} not found");
        }

        _context.Constituencies.Remove(constituency);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("by-district/{districtId}")]
    public async Task<ActionResult<IEnumerable<ConstituencyDto>>> GetConstituenciesByDistrictId(Guid districtId)
    {
        _logger.LogInformation("Getting constituencies for district ID: {DistrictId}", districtId);
        var constituencies = await _context.Constituencies
            .Where(c => c.Districtid == districtId)
            .Select(c => new ConstituencyDto
            {
                Id = c.Id,
                Name = c.Name,
                Number = c.Number,
                Zoneid = c.Zoneid,
                Districtid = c.Districtid
            })
            .ToListAsync();

        if (!constituencies.Any())
        {
            _logger.LogWarning("No constituencies found for district ID: {DistrictId}", districtId);
            return NotFound($"No constituencies found for district ID: {districtId}");
        }

        return Ok(constituencies);
    }
}
