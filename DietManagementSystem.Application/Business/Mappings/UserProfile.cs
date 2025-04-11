using AutoMapper;
using DietManagementSystem.Application.Business.Dtos.Client;
using DietManagementSystem.Application.Business.Dtos.Dietitian;
using DietManagementSystem.Domain.Entities;

namespace DietManagementSystem.Application.Business.Mappings;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<AppUser, ClientResponseDto>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.ClientProfile!.UserId))
            .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientProfile!.Id))
            .ForMember(dest => dest.DietitianId, opt => opt.MapFrom(src => src.ClientProfile!.DietitianId))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => "User"))
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.ClientProfile!.Age))
            .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.ClientProfile!.Height))
            .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.ClientProfile!.Weight));

        CreateMap<AppUser, DietitianResponseDto>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.DietitianProfile!.UserId))
            .ForMember(dest => dest.DietitianId, opt => opt.MapFrom(src => src.DietitianProfile!.Id))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => "Dietitian"))
            .ForMember(dest => dest.Profession, opt => opt.MapFrom(src => src.DietitianProfile!.Profession))
            .ForMember(dest => dest.Bio, opt => opt.MapFrom(src => src.DietitianProfile!.Bio));
    }
}