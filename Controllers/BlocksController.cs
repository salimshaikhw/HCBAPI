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
public class BlocksController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BlocksController> _logger;

    public BlocksController(ApplicationDbContext context, ILogger<BlocksController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BlockDto>>> GetBlocks()
    {
        _logger.LogInformation("Getting all blocks");
        var blocks = await _context.Blocks
            .Select(b => new BlockDto
            {
                Id = b.Id,
                Number = b.Number,
                Name = b.Name,
                Constituencynumber = b.Constituencynumber
            })
            .ToListAsync();
        return Ok(blocks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BlockDto>> GetBlock(Guid id)
    {
        _logger.LogInformation("Getting block with ID: {Id}", id);
        var block = await _context.Blocks.FindAsync(id);

        if (block == null)
        {
            _logger.LogWarning("Block with ID {Id} not found", id);
            throw new KeyNotFoundException($"Block with ID {id} not found");
        }

        var blockDto = new BlockDto
        {
            Id = block.Id,
            Number = block.Number,
            Name = block.Name,
            Constituencynumber = block.Constituencynumber
        };
        return Ok(blockDto);
    }

    [HttpPost]
    public async Task<ActionResult<BlockDto>> CreateBlock(CreateBlockDto createDto)
    {
        _logger.LogInformation("Creating new block: {Number}", createDto.Number);
        var block = new Block
        {
            Id = Guid.NewGuid(),
            Number = createDto.Number,
            Name = createDto.Name,
            Constituencynumber = createDto.Constituencynumber
        };

        _context.Blocks.Add(block);
        await _context.SaveChangesAsync();

        var blockDto = new BlockDto
        {
            Id = block.Id,
            Number = block.Number,
            Name = block.Name,
            Constituencynumber = block.Constituencynumber
        };
        return CreatedAtAction(nameof(GetBlock), new { id = block.Id }, blockDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBlock(Guid id, UpdateBlockDto updateDto)
    {
        _logger.LogInformation("Updating block with ID: {Id}", id);
        var block = await _context.Blocks.FindAsync(id);

        if (block == null)
        {
            _logger.LogWarning("Block with ID {Id} not found", id);
            throw new KeyNotFoundException($"Block with ID {id} not found");
        }

        block.Number = updateDto.Number;
        block.Name = updateDto.Name;
        block.Constituencynumber = updateDto.Constituencynumber;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBlock(Guid id)
    {
        _logger.LogInformation("Deleting block with ID: {Id}", id);
        var block = await _context.Blocks.FindAsync(id);

        if (block == null)
        {
            _logger.LogWarning("Block with ID {Id} not found", id);
            throw new KeyNotFoundException($"Block with ID {id} not found");
        }

        _context.Blocks.Remove(block);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
