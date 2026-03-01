using Microsoft.AspNetCore.Mvc;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Repositories;

namespace OfficeSpaceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SupportRequestsController : ControllerBase
{
    private readonly SupportRequestRepository _repo;

    public SupportRequestsController(SupportRequestRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<List<SupportRequest>>> GetAll() => await _repo.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<SupportRequest>> GetById(string id)
    {
        var req = await _repo.GetByIdAsync(id);
        return req is null ? NotFound() : Ok(req);
    }

    [HttpGet("open")]
    public async Task<ActionResult<List<SupportRequest>>> GetOpen() =>
        await _repo.GetByStatusAsync(SupportStatus.Open);

    [HttpGet("by-customer/{customerId}")]
    public async Task<ActionResult<List<SupportRequest>>> GetByCustomer(string customerId) =>
        await _repo.GetByCustomerAsync(customerId);

    [HttpPost]
    public async Task<ActionResult<SupportRequest>> Create(SupportRequest request)
    {
        request.CreatedAt = DateTime.UtcNow;
        request.Status = SupportStatus.Open;
        await _repo.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, SupportRequest request)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        request.Id = id;
        await _repo.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpPatch("{id}/resolve")]
    public async Task<IActionResult> Resolve(string id, [FromBody] ResolveSupportRequestDto dto)
    {
        var req = await _repo.GetByIdAsync(id);
        if (req is null) return NotFound();
        req.Status = SupportStatus.Resolved;
        req.Resolution = dto?.Resolution ?? string.Empty;
        req.ResolvedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(id, req);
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
