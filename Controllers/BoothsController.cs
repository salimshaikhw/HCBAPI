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
public class BoothsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BoothsController> _logger;

    public BoothsController(ApplicationDbContext context, ILogger<BoothsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoothDto>>> GetBooths()
    {
        _logger.LogInformation("Getting all booths");
        var booths = await _context.Booths
            .Select(b => new BoothDto
            {
                Id = b.Id,
                Number = b.Number,
                Name = b.Name,
                Constituencynumber = b.Constituencynumber,
                Blocknumber = b.Blocknumber
            })
            .ToListAsync();
        return Ok(booths);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BoothDto>> GetBooth(Guid id)
    {
        _logger.LogInformation("Getting booth with ID: {Id}", id);
        var booth = await _context.Booths.FindAsync(id);

        if (booth == null)
        {
            _logger.LogWarning("Booth with ID {Id} not found", id);
            throw new KeyNotFoundException($"Booth with ID {id} not found");
        }

        var boothDto = new BoothDto
        {
            Id = booth.Id,
            Number = booth.Number,
            Name = booth.Name,
            Constituencynumber = booth.Constituencynumber,
            Blocknumber = booth.Blocknumber
        };
        return Ok(boothDto);
    }

    [HttpPost]
    public async Task<ActionResult<BoothDto>> CreateBooth(CreateBoothDto createDto)
    {
        _logger.LogInformation("Creating new booth: {Name}", createDto.Name);
        var booth = new Booth
        {
            Id = Guid.NewGuid(),
            Number = createDto.Number,
            Name = createDto.Name,
            Constituencynumber = createDto.Constituencynumber,
            Blocknumber = createDto.Blocknumber
        };

        _context.Booths.Add(booth);
        await _context.SaveChangesAsync();

        var boothDto = new BoothDto
        {
            Id = booth.Id,
            Number = booth.Number,
            Name = booth.Name,
            Constituencynumber = booth.Constituencynumber,
            Blocknumber = booth.Blocknumber
        };
        return CreatedAtAction(nameof(GetBooth), new { id = booth.Id }, boothDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooth(Guid id, UpdateBoothDto updateDto)
    {
        _logger.LogInformation("Updating booth with ID: {Id}", id);
        var booth = await _context.Booths.FindAsync(id);

        if (booth == null)
        {
            _logger.LogWarning("Booth with ID {Id} not found", id);
            throw new KeyNotFoundException($"Booth with ID {id} not found");
        }

        booth.Number = updateDto.Number;
        booth.Name = updateDto.Name;
        booth.Constituencynumber = updateDto.Constituencynumber;
        booth.Blocknumber = updateDto.Blocknumber;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooth(Guid id)
    {
        _logger.LogInformation("Deleting booth with ID: {Id}", id);
        var booth = await _context.Booths.FindAsync(id);

        if (booth == null)
        {
            _logger.LogWarning("Booth with ID {Id} not found", id);
            throw new KeyNotFoundException($"Booth with ID {id} not found");
        }

        _context.Booths.Remove(booth);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("by-constituency/{constituencyNumber}")]
    public async Task<ActionResult<IEnumerable<BoothDto>>> GetBoothsByConstituencyNumber(int constituencyNumber)
    {
        _logger.LogInformation("Getting booths for constituency number: {ConstituencyNumber}", constituencyNumber);
        var booths = await _context.Booths
            .Where(b => b.Constituencynumber == constituencyNumber)
            .Select(b => new BoothDto
            {
                Id = b.Id,
                Number = b.Number,
                Name = b.Name,
                Constituencynumber = b.Constituencynumber,
                Blocknumber = b.Blocknumber
            })
            .ToListAsync();

        if (!booths.Any())
        {
            _logger.LogWarning("No booths found for constituency number: {ConstituencyNumber}", constituencyNumber);
            return NotFound($"No booths found for constituency number: {constituencyNumber}");
        }

        return Ok(booths);
    }
}
