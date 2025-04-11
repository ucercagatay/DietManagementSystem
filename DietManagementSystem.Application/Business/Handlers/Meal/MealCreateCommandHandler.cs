using DietManagementSystem.Application.Business.Commands;
using DietManagementSystem.Application.Business.Dtos.Meal;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Meal;

public class MealCreateCommandHandler : IRequestHandler<MealCreateCommand , MealResponseDto>
{
    private readonly IMealService _mealService;

    public MealCreateCommandHandler(IMealService mealService)
    {
        _mealService = mealService;
    }
    public async Task<MealResponseDto> Handle(MealCreateCommand request, CancellationToken cancellationToken)
    {
        var meal = await _mealService.CreateMealAsync(request.Meal);
        return meal;
    }
}