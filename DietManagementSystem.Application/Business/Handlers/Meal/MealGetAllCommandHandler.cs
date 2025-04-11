using DietManagementSystem.Application.Business.Commands;
using DietManagementSystem.Application.Business.Dtos.Meal;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Meal;

public class MealGetAllCommandHandler : IRequestHandler<MealGetAllCommand,List<MealResponseDto>>
{
    private readonly IMealService _mealService;

    public MealGetAllCommandHandler(IMealService mealService)
    {
        _mealService = mealService;
    }

    public async Task<List<MealResponseDto>> Handle(MealGetAllCommand request, CancellationToken cancellationToken)
    {
        var meal = await _mealService.GetAllMealsAsync(request.Skip,request.Take);
        return meal;
    }
}