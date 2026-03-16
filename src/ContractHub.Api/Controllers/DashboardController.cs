using ContractHub.Application.Dashboard;
using ContractHub.Application.Dashboard.Dtos;
using ContractHub.Application.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ContractHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary(CancellationToken cancellationToken)
    {
        var summary = await _dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }

    [HttpGet("expiring-contracts")]
    public async Task<ActionResult<IReadOnlyList<ContractDto>>> GetExpiringContracts([FromQuery] int days = 30, CancellationToken cancellationToken = default)
    {
        var contracts = await _dashboardService.GetExpiringContractsAsync(days, cancellationToken);
        return Ok(contracts);
    }
}

