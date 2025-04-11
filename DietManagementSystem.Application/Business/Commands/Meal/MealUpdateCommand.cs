using DietManagementSystem.Application.Business.Dtos.Meal;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands;

public class MealUpdateCommand : IRequest<MealResponseDto>
{
    public Guid Id { get; set; }
    public MealCreateDto Meal { get; set; } = null!;

}