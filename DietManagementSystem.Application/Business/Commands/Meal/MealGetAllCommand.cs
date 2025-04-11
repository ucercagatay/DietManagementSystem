using DietManagementSystem.Application.Business.Dtos.Meal;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands;

public class MealGetAllCommand : IRequest<List<MealResponseDto>>
{
    public int Skip { get; set; }
    public int Take { get; set; }
}