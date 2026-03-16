using AutoMapper;
using ContractHub.Application.Clients.Dtos;
using ContractHub.Application.Contracts.Dtos;
using ContractHub.Application.Notifications.Dtos;
using ContractHub.Application.Profile.Dtos;
using ContractHub.Application.Settings.Dtos;
using ContractHub.Domain.Entities;

namespace ContractHub.Application.Mappings;

public class ApplicationMappingProfile : AutoMapper.Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Contract, ContractDto>();
        CreateMap<Contract, ContractDetailsDto>()
            .ForMember(d => d.ClientName, opt => opt.MapFrom(s => s.Client != null ? s.Client.Name : string.Empty));
        CreateMap<CreateContractRequest, Contract>();
        CreateMap<UpdateContractRequest, Contract>();

        CreateMap<Client, ClientDto>();
        CreateMap<Client, ClientDetailsDto>();
        CreateMap<CreateClientRequest, Client>();
        CreateMap<UpdateClientRequest, Client>();

        CreateMap<Notification, NotificationDto>().ReverseMap();

        CreateMap<UserProfile, ProfileDto>().ReverseMap();
        CreateMap<UserProfile, SettingsDto>()
            .ForMember(d => d.NotificationsEnabled, opt => opt.MapFrom(_ => true));
        CreateMap<SettingsDto, UserProfile>();
    }
}

