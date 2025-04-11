using DietManagementSystem.Application.Business.Commands;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Meal;

public class MealDeleteCommandHandler : IRequestHandler<MealDeleteCommand , string>
{
    private readonly IMealService _mealService;

    public MealDeleteCommandHandler(IMealService mealService)
    {
        _mealService = mealService;
    }
    public async Task<string> Handle(MealDeleteCommand request, CancellationToken cancellationToken)
    {
        var meal = await _mealService.DeleteMealAsync(request.Id);
        return meal;
    }
}