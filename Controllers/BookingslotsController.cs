using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panjab_HCB.Data;
using Panjab_HCB.DTOs;
using Panjab_HCB.Models;

namespace Panjab_HCB.Controllers;
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class BookingslotsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BookingslotsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Bookingslots
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingslotDto>>> GetBookingslots()
    {
        var bookingslots = await _context.Bookingslots.ToListAsync();
        
        var dtos = bookingslots.Select(b => new BookingslotDto
        {
            Id = b.Id,
            Name = b.Name,
            StartTime = b.StartTime.ToString(@"hh\:mm\:ss"),
            EndTime = b.EndTime.ToString(@"hh\:mm\:ss"),
            MaxCount = b.MaxCount,
            IsActive = b.IsActive
        }).ToList();

        return Ok(dtos);
    }

    // GET: api/Bookingslots/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingslotDto>> GetBookingslot(int id)
    {
        var bookingslot = await _context.Bookingslots.FindAsync(id);

        if (bookingslot == null)
        {
            return NotFound();
        }

        var dto = new BookingslotDto
        {
            Id = bookingslot.Id,
            Name = bookingslot.Name,
            StartTime = bookingslot.StartTime.ToString(@"hh\:mm\:ss"),
            EndTime = bookingslot.EndTime.ToString(@"hh\:mm\:ss"),
            MaxCount = bookingslot.MaxCount,
            IsActive = bookingslot.IsActive
        };

        return Ok(dto);
    }

    // POST: api/Bookingslots
    [HttpPost]
    public async Task<ActionResult<BookingslotDto>> PostBookingslot(BookingslotDto dto)
    {
        var bookingslot = new Bookingslot
        {
            Name = dto.Name,
            StartTime = dto.StartTimeValue,
            EndTime = dto.EndTimeValue,
            MaxCount = dto.MaxCount,
            IsActive = dto.IsActive
        };

        _context.Bookingslots.Add(bookingslot);
        await _context.SaveChangesAsync();

        dto.Id = bookingslot.Id;

        return CreatedAtAction(nameof(GetBookingslot), new { id = bookingslot.Id }, dto);
    }

    // PUT: api/Bookingslots/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBookingslot(int id, BookingslotDto dto)
    {
        if (id != dto.Id)
        {
            return BadRequest();
        }

        var bookingslot = await _context.Bookingslots.FindAsync(id);
        if (bookingslot == null)
        {
            return NotFound();
        }

        bookingslot.Name = dto.Name;
        bookingslot.StartTime = dto.StartTimeValue;
        bookingslot.EndTime = dto.EndTimeValue;
        bookingslot.MaxCount = dto.MaxCount;
        bookingslot.IsActive = dto.IsActive;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BookingslotExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/Bookingslots/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBookingslot(int id)
    {
        var bookingslot = await _context.Bookingslots.FindAsync(id);
        if (bookingslot == null)
        {
            return NotFound();
        }

        _context.Bookingslots.Remove(bookingslot);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BookingslotExists(int id)
    {
        return _context.Bookingslots.Any(e => e.Id == id);
    }
}
