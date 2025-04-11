using DietManagementSystem.Application.Business.Dtos.Meal;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands;

public class MealCreateCommand : IRequest<MealResponseDto>
{
    public MealCreateDto Meal { get; set; } = null!;
}