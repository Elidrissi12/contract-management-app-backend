using ContractHub.Application.Settings.Dtos;

namespace ContractHub.Application.Settings;

public interface ISettingsService
{
    Task<SettingsDto> GetSettingsAsync(CancellationToken cancellationToken = default);
    Task<SettingsDto> UpdateSettingsAsync(SettingsDto settings, CancellationToken cancellationToken = default);
}

