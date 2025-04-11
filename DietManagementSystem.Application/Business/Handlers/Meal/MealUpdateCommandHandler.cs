using DietManagementSystem.Application.Business.Commands;
using DietManagementSystem.Application.Business.Dtos.Meal;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Meal;

public class MealUpdateCommandHandler : IRequestHandler<MealUpdateCommand , MealResponseDto>
{
    private readonly IMealService _mealService;

    public MealUpdateCommandHandler(IMealService mealService)
    {
        _mealService = mealService;
    }

    public async Task<MealResponseDto> Handle(MealUpdateCommand request, CancellationToken cancellationToken)
    {
        var meal = await _mealService.UpdateMealAsync(request.Id,request.Meal);
        return meal;
        
    }
}