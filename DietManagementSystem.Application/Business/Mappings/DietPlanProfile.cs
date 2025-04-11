using AutoMapper;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Domain.Entities;

namespace DietManagementSystem.Application.Business.Mappings;

public class DietPlanProfile : Profile
{
    public DietPlanProfile()
    {
        CreateMap<DietPlan, DietPlanResponseDto>()
            .ForMember(dest => dest.Meals, 
                opt => opt.MapFrom(src => src.DietPlanMeals.Select(dp => dp.Meal)));

    }
}