using AutoMapper;
using ContractHub.Application.Profile;
using ContractHub.Application.Profile.Dtos;
using ContractHub.Application.Settings;
using ContractHub.Application.Settings.Dtos;
using ContractHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractHub.Infrastructure.Services;

public class ProfileService : IProfileService
{
    private readonly ContractHubDbContext _dbContext;
    private readonly IMapper _mapper;

    public ProfileService(ContractHubDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<ProfileDto?> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateDefaultProfileAsync(cancellationToken);
        return _mapper.Map<ProfileDto>(profile);
    }

    public async Task<ProfileDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateDefaultProfileAsync(cancellationToken);

        profile.FullName = request.FullName;
        profile.Company = request.Company;
        profile.PreferredLanguage = request.PreferredLanguage;
        profile.PreferredTheme = request.PreferredTheme;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProfileDto>(profile);
    }

    private async Task<UserProfile> GetOrCreateDefaultProfileAsync(CancellationToken cancellationToken)
    {
        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(cancellationToken);
        if (profile != null)
        {
            return profile;
        }

        profile = new UserProfile
        {
            Id = Guid.NewGuid(),
            FullName = "Default User",
            Email = "user@example.com",
            PreferredLanguage = "en",
            PreferredTheme = "light"
        };

        _dbContext.UserProfiles.Add(profile);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return profile;
    }
}

public class SettingsService : ISettingsService
{
    private readonly ContractHubDbContext _dbContext;
    private readonly IMapper _mapper;

    public SettingsService(ContractHubDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<SettingsDto> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(cancellationToken);
        if (profile == null)
        {
            profile = new UserProfile
            {
                Id = Guid.NewGuid(),
                FullName = "Default User",
                Email = "user@example.com",
                PreferredLanguage = "en",
                PreferredTheme = "light"
            };

            _dbContext.UserProfiles.Add(profile);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return _mapper.Map<SettingsDto>(profile);
    }

    public async Task<SettingsDto> UpdateSettingsAsync(SettingsDto settings, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(cancellationToken)
                      ?? new UserProfile
                      {
                          Id = Guid.NewGuid(),
                          FullName = "Default User",
                          Email = "user@example.com"
                      };

        profile.PreferredLanguage = settings.PreferredLanguage;
        profile.PreferredTheme = settings.PreferredTheme;

        if (_dbContext.Entry(profile).State == EntityState.Detached)
        {
            _dbContext.UserProfiles.Add(profile);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<SettingsDto>(profile);
    }
}

