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
public class CentersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CentersController> _logger;

    public CentersController(ApplicationDbContext context, ILogger<CentersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CenterDto>>> GetCenters()
    {
        _logger.LogInformation("Getting all Centers");
        var centers = await _context.Centers
            .Select(c => new CenterDto
            {
                Id = c.Id,
                CenterUid = c.CenterUid,
                Name = c.Name,
                Address = c.Address,
                Townid = c.Townid,
                
            })
            .ToListAsync();
        return Ok(centers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CenterDto>> GetCenter(Guid id)
    {
        _logger.LogInformation("Getting Center with ID: {Id}", id);
        var center = await _context.Centers.FindAsync(id);

        if (center == null)
        {
            _logger.LogWarning("Center with ID {Id} not found", id);
            throw new KeyNotFoundException($"Center with ID {id} not found");
        }

        var centerDto = new CenterDto
        {
            Id = center.Id,
            CenterUid = center.CenterUid,
            Name = center.Name,
            Address = center.Address,
            Townid = center.Townid,
            
        };
        return Ok(centerDto);
    }

    [HttpPost]
    public async Task<ActionResult<CenterDto>> CreateCenter(CreateCenterDto createDto)
    {
        _logger.LogInformation("Creating new Center: {Name}", createDto.Name);
        var center = new Center
        {
            Id = Guid.NewGuid(),
            CenterUid = createDto.CenterUid,
            Name = createDto.Name,
            Address = createDto.Address,
            Townid = createDto.Townid,
            
        };

        _context.Centers.Add(center);
        await _context.SaveChangesAsync();

        var centerDto = new CenterDto
        {
            Id = center.Id,
            CenterUid = center.CenterUid,
            Name = center.Name,
            Address = center.Address,
            Townid = center.Townid,
            
        };
        return CreatedAtAction(nameof(GetCenter), new { id = center.Id }, centerDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CenterDto>> UpdateCenter(Guid id, UpdateCenterDto updateDto)
    {
        _logger.LogInformation("Updating Center with ID: {Id}", id);
        var center = await _context.Centers.FindAsync(id);

        if (center == null)
        {
            _logger.LogWarning("Center with ID {Id} not found", id);
            throw new KeyNotFoundException($"Center with ID {id} not found");
        }

        // Update center properties
        center.Name = updateDto.Name;
        center.Address = updateDto.Address;
        center.Townid = updateDto.Townid;
        center.CenterUid = updateDto.CenterUid;

        try
        {
            await _context.SaveChangesAsync();
            _logger.LogInformation("Successfully updated Center with ID: {Id}", id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error updating Center with ID: {Id}", id);
            throw;
        }

        // Return updated center data for UI refresh
        var centerDto = new CenterDto
        {
            Id = center.Id,
            CenterUid = center.CenterUid,
            Name = center.Name,
            Address = center.Address,
            Townid = center.Townid
        };

        return Ok(centerDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCenter(Guid id)
    {
        _logger.LogInformation("Deleting Center with ID: {Id}", id);
        var center = await _context.Centers.FindAsync(id);

        if (center == null)
        {
            _logger.LogWarning("Center with ID {Id} not found", id);
            throw new KeyNotFoundException($"Center with ID {id} not found");
        }

        _context.Centers.Remove(center);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("by-town/{townId}")]
    public async Task<ActionResult<IEnumerable<CenterDto>>> GetCentersByTownId(Guid townId)
    {
        #region GetByTownIdFromTownTable
        //_logger.LogInformation("Getting centers for town ID: {TownId}", townId);
        //var centers = await _context.Centers
        //    .Where(c => c.Townid == townId)
        //    .Select(c => new CenterDto
        //    {
        //        Id = c.Id,
        //        CenterUid = c.CenterUid,
        //        Name = c.Name,
        //        Address = c.Address,
        //        Townid = c.Townid
        //    })
        //    .ToListAsync();

        //if (!centers.Any())
        //{
        //    _logger.LogWarning("No centers found for town ID: {TownId}", townId);
        //    return NotFound($"No centers found for town ID: {townId}");
        //}

        //return Ok(centers); 
        #endregion

        _logger.LogInformation("Getting centers mapped to town ID: {TownId}", townId);

        // First, get the center IDs from town_csc_mapping table
        var centerIds = await _context.TownCscMappings
            .Where(tcm => tcm.Townid == townId)
            .Select(tcm => tcm.Cscid)
            .ToListAsync();

        _logger.LogInformation("Found {Count} center IDs mapped to town ID: {TownId}", centerIds.Count, townId);

        // If no mappings found, return empty list for better UI handling
        if (!centerIds.Any())
        {
            _logger.LogInformation("No center mappings found for town ID: {TownId}, returning empty list", townId);
            return Ok(new List<CenterDto>());
        }

        // Then, fetch the center data from centers table using these IDs
        var centers = await _context.Centers
            .Where(c => centerIds.Contains(c.Id))
            .Select(c => new CenterDto
            {
                Id = c.Id,
                CenterUid = c.CenterUid,
                Name = c.Name,
                Address = c.Address,
                Townid = c.Townid
            })
            .ToListAsync();

        _logger.LogInformation("Retrieved {Count} centers for town ID: {TownId}", centers.Count, townId);

        return Ok(centers);
    }

    [HttpGet("with-town-mapping")]
    public async Task<ActionResult<IEnumerable<object>>> GetAllCentersWithTownMapping()
    {
        _logger.LogInformation("Getting all centers with town mapping information");

        var centersWithTowns = await _context.TownCscMappings
            .Include(tcm => tcm.Center)
            .Include(tcm => tcm.Town)
            .Select(tcm => new
            {
                CenterUid = tcm.Center!.CenterUid,
                TownName = tcm.Town!.Name,
                CenterAddress = tcm.Center!.Address,
                CenterId = tcm.Center!.Id,
                TownId = tcm.Town!.Id
            })
            .ToListAsync();

        _logger.LogInformation("Retrieved {Count} center-town mappings", centersWithTowns.Count);

        return Ok(centersWithTowns);
    }

    [HttpGet("with-town-names")]
    public async Task<ActionResult<IEnumerable<object>>> GetAllCentersWithTownNames()
    {
        _logger.LogInformation("Getting all centers with town names");

        var centersWithTowns = await _context.Centers
            .Join(_context.Towns,
                center => center.Townid,
                town => town.Id,
                (center, town) => new
                {
                    Id = center.Id,
                    CenterUid = center.CenterUid,
                    Name = center.Name,
                    Address = center.Address,
                    Townid = center.Townid,
                    TownName = town.Name
                })
            .ToListAsync();

        _logger.LogInformation("Retrieved {Count} centers with town names", centersWithTowns.Count);

        return Ok(centersWithTowns);
    }

    //[HttpGet("by-town-mapping/{townId}")]
    //public async Task<ActionResult<IEnumerable<CenterDto>>> GetCentersByTownMapping(Guid townId)
    //{
    //    _logger.LogInformation("Getting centers mapped to town ID: {TownId}", townId);
        
    //    // First, get the center IDs from town_csc_mapping table
    //    var centerIds = await _context.TownCscMappings
    //        .Where(tcm => tcm.Townid == townId)
    //        .Select(tcm => tcm.Cscid)
    //        .ToListAsync();

    //    _logger.LogInformation("Found {Count} center IDs mapped to town ID: {TownId}", centerIds.Count, townId);

    //    if (!centerIds.Any())
    //    {
    //        _logger.LogWarning("No center mappings found for town ID: {TownId}", townId);
    //        return NotFound($"No center mappings found for town ID: {townId}");
    //    }

    //    // Then, fetch the center data from centers table using these IDs
    //    var centers = await _context.Centers
    //        .Where(c => centerIds.Contains(c.Id))
    //        .Select(c => new CenterDto
    //        {
    //            Id = c.Id,
    //            CenterUid = c.CenterUid,
    //            Name = c.Name,
    //            Address = c.Address,
    //            Townid = c.Townid
    //        })
    //        .ToListAsync();

    //    _logger.LogInformation("Retrieved {Count} centers for town ID: {TownId}", centers.Count, townId);

    //    if (!centers.Any())
    //    {
    //        _logger.LogWarning("No centers found for the mapped center IDs");
    //        return NotFound($"No centers found for the mapped center IDs");
    //    }

    //    return Ok(centers);
    //}
}
