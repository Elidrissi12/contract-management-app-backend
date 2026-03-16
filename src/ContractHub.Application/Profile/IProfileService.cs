using ContractHub.Application.Profile.Dtos;

namespace ContractHub.Application.Profile;

public interface IProfileService
{
    Task<ProfileDto?> GetProfileAsync(CancellationToken cancellationToken = default);
    Task<ProfileDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default);
}

