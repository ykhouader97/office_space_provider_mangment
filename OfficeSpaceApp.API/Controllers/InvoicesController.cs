using Microsoft.AspNetCore.Mvc;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Repositories;
using OfficeSpaceApp.API.Services;

namespace OfficeSpaceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly InvoiceRepository _repo;
    private readonly InvoiceService _service;

    public InvoicesController(InvoiceRepository repo, InvoiceService service)
    {
        _repo = repo;
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Invoice>>> GetAll() => await _repo.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Invoice>> GetById(string id)
    {
        var invoice = await _repo.GetByIdAsync(id);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpGet("by-customer/{customerId}")]
    public async Task<ActionResult<List<Invoice>>> GetByCustomer(string customerId) =>
        await _repo.GetByCustomerAsync(customerId);

    [HttpGet("unpaid")]
    public async Task<ActionResult<List<Invoice>>> GetUnpaid() =>
        await _repo.GetByStatusAsync(InvoiceStatus.Unpaid);

    [HttpGet("overdue")]
    public async Task<ActionResult<List<Invoice>>> GetOverdue() =>
        await _repo.GetByStatusAsync(InvoiceStatus.Overdue);

    [HttpGet("by-contract/{contractId}")]
    public async Task<ActionResult<List<Invoice>>> GetByContract(string contractId) =>
        await _repo.GetByContractAsync(contractId);

    [HttpPost]
    public async Task<ActionResult<Invoice>> Create(Invoice invoice)
    {
        invoice.CreatedAt = DateTime.UtcNow;
        await _repo.CreateAsync(invoice);
        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
    }

    [HttpPost("generate-monthly")]
    public async Task<ActionResult<List<Invoice>>> GenerateMonthly([FromQuery] int month, [FromQuery] int year)
    {
        if (month < 1 || month > 12) return BadRequest("Invalid month");
        if (year < 2000) return BadRequest("Invalid year");
        var generated = await _service.GenerateMonthlyInvoicesAsync(month, year);
        return Ok(generated);
    }

    [HttpPatch("{id}/pay")]
    public async Task<IActionResult> MarkAsPaid(string id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _repo.MarkAsPaidAsync(id);
        return NoContent();
    }

    [HttpPost("update-overdue")]
    public async Task<IActionResult> UpdateOverdue()
    {
        await _service.UpdateOverdueInvoicesAsync();
        return Ok(new { message = "Overdue invoices updated" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Invoice invoice)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        invoice.Id = id;
        await _repo.UpdateAsync(id, invoice);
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
