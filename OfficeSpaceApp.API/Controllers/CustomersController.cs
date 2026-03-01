using Microsoft.AspNetCore.Mvc;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Repositories;

namespace OfficeSpaceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly CustomerRepository _repo;

    public CustomersController(CustomerRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<List<Customer>>> GetAll() => await _repo.GetAllAsync();

    [HttpGet("active")]
    public async Task<ActionResult<List<Customer>>> GetActive() => await _repo.GetActiveAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetById(string id)
    {
        var customer = await _repo.GetByIdAsync(id);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Create(Customer customer)
    {
        customer.CreatedAt = DateTime.UtcNow;
        await _repo.CreateAsync(customer);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Customer customer)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        customer.Id = id;
        await _repo.UpdateAsync(id, customer);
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
