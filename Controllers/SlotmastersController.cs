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
public class SlotmastersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SlotmastersController> _logger;

    public SlotmastersController(ApplicationDbContext context, ILogger<SlotmastersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SlotmasterDto>>> GetSlotmasters()
    {
        _logger.LogInformation("Getting all slotmasters");
        var slotmasters = await _context.Slotmasters
            .Select(s => new SlotmasterDto
            {
                Id = s.Id,
                Name = s.Name,
                
            })
            .ToListAsync();
        return Ok(slotmasters);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SlotmasterDto>> GetSlotmaster(int id)
    {
        _logger.LogInformation("Getting slotmaster with ID: {Id}", id);
        var slotmaster = await _context.Slotmasters.FindAsync(id);

        if (slotmaster == null)
        {
            _logger.LogWarning("Slotmaster with ID {Id} not found", id);
            throw new KeyNotFoundException($"Slotmaster with ID {id} not found");
        }

        var slotmasterDto = new SlotmasterDto
        {
            Id = slotmaster.Id,
            Name = slotmaster.Name,
            
        };
        return Ok(slotmasterDto);
    }

    [HttpPost]
    public async Task<ActionResult<SlotmasterDto>> CreateSlotmaster(CreateSlotmasterDto createDto)
    {
        _logger.LogInformation("Creating new slotmaster: {Name}", createDto.Name);
        var slotmaster = new Slotmaster
        {
            Name = createDto.Name,
            
        };

        _context.Slotmasters.Add(slotmaster);
        await _context.SaveChangesAsync();

        var slotmasterDto = new SlotmasterDto
        {
            Id = slotmaster.Id,
            Name = slotmaster.Name,
            
        };
        return CreatedAtAction(nameof(GetSlotmaster), new { id = slotmaster.Id }, slotmasterDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSlotmaster(int id, UpdateSlotmasterDto updateDto)
    {
        _logger.LogInformation("Updating slotmaster with ID: {Id}", id);
        var slotmaster = await _context.Slotmasters.FindAsync(id);

        if (slotmaster == null)
        {
            _logger.LogWarning("Slotmaster with ID {Id} not found", id);
            throw new KeyNotFoundException($"Slotmaster with ID {id} not found");
        }

        slotmaster.Name = updateDto.Name;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSlotmaster(int id)
    {
        _logger.LogInformation("Deleting slotmaster with ID: {Id}", id);
        var slotmaster = await _context.Slotmasters.FindAsync(id);

        if (slotmaster == null)
        {
            _logger.LogWarning("Slotmaster with ID {Id} not found", id);
            throw new KeyNotFoundException($"Slotmaster with ID {id} not found");
        }

        _context.Slotmasters.Remove(slotmaster);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
