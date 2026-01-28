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
public class TownsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TownsController> _logger;

    public TownsController(ApplicationDbContext context, ILogger<TownsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TownDto>>> GetTowns()
    {
        _logger.LogInformation("Getting all towns");
        var towns = await _context.Towns
            .Select(t => new TownDto
            {
                Id = t.Id,
                Name = t.Name,
                Constituencynumber = t.Constituencynumber,
                Blocknumber = t.Blocknumber
            })
            .ToListAsync();
        return Ok(towns);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TownDto>> GetTown(Guid id)
    {
        _logger.LogInformation("Getting town with ID: {Id}", id);
        var town = await _context.Towns.FindAsync(id);

        if (town == null)
        {
            _logger.LogWarning("Town with ID {Id} not found", id);
            throw new KeyNotFoundException($"Town with ID {id} not found");
        }

        var townDto = new TownDto
        {
            Id = town.Id,
            Name = town.Name,
            Constituencynumber = town.Constituencynumber,
            Blocknumber = town.Blocknumber
        };
        return Ok(townDto);
    }

    [HttpPost]
    public async Task<ActionResult<TownDto>> CreateTown(CreateTownDto createDto)
    {
        _logger.LogInformation("Creating new town: {Name}", createDto.Name);
        var town = new Town
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name,
            Constituencynumber = createDto.Constituencynumber,
            Blocknumber = createDto.Blocknumber
        };

        _context.Towns.Add(town);
        await _context.SaveChangesAsync();

        var townDto = new TownDto
        {
            Id = town.Id,
            Name = town.Name,
            Constituencynumber = town.Constituencynumber,
            Blocknumber = town.Blocknumber
        };
        return CreatedAtAction(nameof(GetTown), new { id = town.Id }, townDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTown(Guid id, UpdateTownDto updateDto)
    {
        _logger.LogInformation("Updating town with ID: {Id}", id);
        var town = await _context.Towns.FindAsync(id);

        if (town == null)
        {
            _logger.LogWarning("Town with ID {Id} not found", id);
            throw new KeyNotFoundException($"Town with ID {id} not found");
        }

        town.Name = updateDto.Name;
        town.Constituencynumber = updateDto.Constituencynumber;
        town.Blocknumber = updateDto.Blocknumber;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTown(Guid id)
    {
        _logger.LogInformation("Deleting town with ID: {Id}", id);
        var town = await _context.Towns.FindAsync(id);

        if (town == null)
        {
            _logger.LogWarning("Town with ID {Id} not found", id);
            throw new KeyNotFoundException($"Town with ID {id} not found");
        }

        _context.Towns.Remove(town);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("by-constituency/{constituencyNumber}")]
    public async Task<ActionResult<IEnumerable<TownDto>>> GetTownsByConstituencyNumber(int constituencyNumber)
    {
        _logger.LogInformation("Getting towns for constituency number: {ConstituencyNumber}", constituencyNumber);
        var towns = await _context.Towns
            .Where(t => t.Constituencynumber == constituencyNumber)
            .Select(t => new TownDto
            {
                Id = t.Id,
                Name = t.Name,
                Constituencynumber = t.Constituencynumber,
                Blocknumber = t.Blocknumber
            })
            .ToListAsync();

        if (!towns.Any())
        {
            _logger.LogWarning("No towns found for constituency number: {ConstituencyNumber}", constituencyNumber);
            return NotFound($"No towns found for constituency number: {constituencyNumber}");
        }

        return Ok(towns);
    }
}
