using DietManagementSystem.Application.Business.Commands;
using DietManagementSystem.Application.Business.Dtos.Meal;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Meal;

public class MealGetByIdCommandHandler : IRequestHandler<MealGetByIdCommand , MealResponseDto>
{
    private readonly IMealService _mealService;

    public MealGetByIdCommandHandler(IMealService mealService)
    {
        _mealService = mealService;
    }
    public async Task<MealResponseDto> Handle(MealGetByIdCommand request, CancellationToken cancellationToken)
    {
        var meal = await _mealService.GetMealByIdAsync(request.Id);
        return meal;    
    }
}