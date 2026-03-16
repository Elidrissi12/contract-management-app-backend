using ContractHub.Application.Settings;
using ContractHub.Application.Settings.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ContractHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly ISettingsService _settingsService;

    public SettingsController(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [HttpGet]
    public async Task<ActionResult<SettingsDto>> GetSettings(CancellationToken cancellationToken)
    {
        var settings = await _settingsService.GetSettingsAsync(cancellationToken);
        return Ok(settings);
    }

    [HttpPut]
    public async Task<ActionResult<SettingsDto>> UpdateSettings([FromBody] SettingsDto dto, CancellationToken cancellationToken)
    {
        var updated = await _settingsService.UpdateSettingsAsync(dto, cancellationToken);
        return Ok(updated);
    }
}

