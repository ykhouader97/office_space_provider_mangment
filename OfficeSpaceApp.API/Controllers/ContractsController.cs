using Microsoft.AspNetCore.Mvc;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Repositories;

namespace OfficeSpaceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly ContractRepository _contractRepo;
    private readonly SpaceRepository _spaceRepo;

    public ContractsController(ContractRepository contractRepo, SpaceRepository spaceRepo)
    {
        _contractRepo = contractRepo;
        _spaceRepo = spaceRepo;
    }

    [HttpGet]
    public async Task<ActionResult<List<Contract>>> GetAll() => await _contractRepo.GetAllAsync();

    [HttpGet("active")]
    public async Task<ActionResult<List<Contract>>> GetActive() => await _contractRepo.GetActiveAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Contract>> GetById(string id)
    {
        var contract = await _contractRepo.GetByIdAsync(id);
        return contract is null ? NotFound() : Ok(contract);
    }

    [HttpGet("by-customer/{customerId}")]
    public async Task<ActionResult<List<Contract>>> GetByCustomer(string customerId) =>
        await _contractRepo.GetByCustomerAsync(customerId);

    [HttpPost]
    public async Task<ActionResult<Contract>> Create(Contract contract)
    {
        contract.CreatedAt = DateTime.UtcNow;
        await _contractRepo.CreateAsync(contract);
        // Mark space as occupied
        await _spaceRepo.UpdateStatusAsync(contract.SpaceId, SpaceStatus.Occupied);
        return CreatedAtAction(nameof(GetById), new { id = contract.Id }, contract);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Contract contract)
    {
        var existing = await _contractRepo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        contract.Id = id;
        await _contractRepo.UpdateAsync(id, contract);
        return NoContent();
    }

    [HttpPatch("{id}/terminate")]
    public async Task<IActionResult> Terminate(string id)
    {
        var contract = await _contractRepo.GetByIdAsync(id);
        if (contract is null) return NotFound();
        contract.Status = ContractStatus.Terminated;
        await _contractRepo.UpdateAsync(id, contract);
        // Free the space
        await _spaceRepo.UpdateStatusAsync(contract.SpaceId, SpaceStatus.Available);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _contractRepo.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await _contractRepo.DeleteAsync(id);
        // Free the space when contract is removed
        await _spaceRepo.UpdateStatusAsync(existing.SpaceId, SpaceStatus.Available);
        return NoContent();
    }
}
