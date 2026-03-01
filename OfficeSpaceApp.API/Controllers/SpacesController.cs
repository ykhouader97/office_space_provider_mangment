using Microsoft.AspNetCore.Mvc;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Repositories;

namespace OfficeSpaceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpacesController : ControllerBase
{
    private readonly SpaceRepository _repo;

    public SpacesController(SpaceRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<List<Space>>> GetAll() => await _repo.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Space>> GetById(string id)
    {
        var space = await _repo.GetByIdAsync(id);
        return space is null ? NotFound() : Ok(space);
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<Space>>> GetAvailable() =>
        await _repo.GetByStatusAsync(SpaceStatus.Available);

    [HttpGet("by-type/{type}")]
    public async Task<ActionResult<List<Space>>> GetByType(SpaceType type) =>
        await _repo.GetByTypeAsync(type);

    [HttpPost]
    public async Task<ActionResult<Space>> Create(Space space)
    {
        space.CreatedAt = DateTime.UtcNow;
        await _repo.CreateAsync(space);
        return CreatedAtAction(nameof(GetById), new { id = space.Id }, space);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Space space)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        space.Id = id;
        await _repo.UpdateAsync(id, space);
        return NoContent();
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(string id, [FromBody] SpaceStatus status)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _repo.UpdateStatusAsync(id, status);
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
