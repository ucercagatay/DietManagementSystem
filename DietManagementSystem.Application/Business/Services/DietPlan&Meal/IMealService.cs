using DietManagementSystem.Application.Business.Dtos.Meal;

namespace DietManagementSystem.Application.Business.Services.DietPlan;

public interface IMealService
{
    Task<MealResponseDto> CreateMealAsync(MealCreateDto meal);
    Task<string> DeleteMealAsync(Guid id);
    Task<List<MealResponseDto>> GetAllMealsAsync(int skip, int take);
    Task<MealResponseDto> GetMealByIdAsync(Guid id);
    Task<MealResponseDto> UpdateMealAsync(Guid id, MealCreateDto mealCreateDto);
}