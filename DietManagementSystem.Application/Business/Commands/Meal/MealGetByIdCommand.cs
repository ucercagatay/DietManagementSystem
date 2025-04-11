using DietManagementSystem.Application.Business.Dtos.Meal;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands;

public class MealGetByIdCommand : IRequest<MealResponseDto>
{
    public Guid Id { get; set; }
}