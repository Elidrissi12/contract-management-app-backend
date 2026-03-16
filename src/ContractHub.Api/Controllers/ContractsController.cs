using ContractHub.Application.Contracts;
using ContractHub.Application.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ContractHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly IContractService _contractService;

    public ContractsController(IContractService contractService)
    {
        _contractService = contractService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ContractDto>>> GetContracts(CancellationToken cancellationToken)
    {
        var contracts = await _contractService.GetContractsAsync(cancellationToken);
        return Ok(contracts);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ContractDetailsDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var contract = await _contractService.GetContractByIdAsync(id, cancellationToken);
        if (contract is null)
        {
            return NotFound();
        }

        return Ok(contract);
    }

    [HttpGet("expiring")]
    public async Task<ActionResult<IReadOnlyList<ContractDto>>> GetExpiring([FromQuery] int days = 30, CancellationToken cancellationToken = default)
    {
        var contracts = await _contractService.GetExpiringContractsAsync(days, cancellationToken);
        return Ok(contracts);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateContractRequest request, CancellationToken cancellationToken)
    {
        var id = await _contractService.CreateContractAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContractRequest request, CancellationToken cancellationToken)
    {
        var updated = await _contractService.UpdateContractAsync(id, request, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _contractService.DeleteContractAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}

