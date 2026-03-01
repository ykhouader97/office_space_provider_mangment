using Microsoft.AspNetCore.Mvc;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Repositories;

namespace OfficeSpaceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingRepository _repo;

    public BookingsController(BookingRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<List<Booking>>> GetAll() => await _repo.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Booking>> GetById(string id)
    {
        var booking = await _repo.GetByIdAsync(id);
        return booking is null ? NotFound() : Ok(booking);
    }

    [HttpGet("by-space/{spaceId}")]
    public async Task<ActionResult<List<Booking>>> GetBySpace(string spaceId) =>
        await _repo.GetBySpaceAsync(spaceId);

    [HttpGet("by-customer/{customerId}")]
    public async Task<ActionResult<List<Booking>>> GetByCustomer(string customerId) =>
        await _repo.GetByCustomerAsync(customerId);

    [HttpGet("check-conflict")]
    public async Task<ActionResult<bool>> CheckConflict(
        [FromQuery] string spaceId,
        [FromQuery] DateTime start,
        [FromQuery] DateTime end,
        [FromQuery] string? excludeId = null)
    {
        var conflict = await _repo.HasConflictAsync(spaceId, start, end, excludeId);
        return Ok(conflict);
    }

    [HttpPost]
    public async Task<ActionResult<Booking>> Create(Booking booking)
    {
        if (booking.StartTime >= booking.EndTime)
            return BadRequest("End time must be after start time.");

        var conflict = await _repo.HasConflictAsync(booking.SpaceId, booking.StartTime, booking.EndTime);
        if (conflict)
            return Conflict(new { message = "This time slot is already booked. Please choose a different time." });

        booking.CreatedAt = DateTime.UtcNow;
        await _repo.CreateAsync(booking);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Booking booking)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();

        var conflict = await _repo.HasConflictAsync(booking.SpaceId, booking.StartTime, booking.EndTime, id);
        if (conflict)
            return Conflict(new { message = "This time slot is already booked." });

        booking.Id = id;
        await _repo.UpdateAsync(id, booking);
        return NoContent();
    }

    [HttpPatch("{id}/cancel")]
    public async Task<IActionResult> Cancel(string id)
    {
        var booking = await _repo.GetByIdAsync(id);
        if (booking is null) return NotFound();
        booking.Status = BookingStatus.Cancelled;
        await _repo.UpdateAsync(id, booking);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _repo.DeleteAsync(id);
        return NoContent();
    }
}
