using AutoMapper;
using DietManagementSystem.Application.Business.Dtos.Meal;
using DietManagementSystem.Domain.Entities;

namespace DietManagementSystem.Application.Business.Mappings;

public class MealProfile : Profile
{
    public MealProfile()
    {
        CreateMap<Meal, MealResponseDto>();
        CreateMap<MealCreateDto, Meal>();
    }
}