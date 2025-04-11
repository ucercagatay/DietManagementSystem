namespace DietManagementSystem.Application.Business.Dtos.Meal;

public class MealResponseDto
{
    public string Title { get; set; } = null!;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Description { get; set; } = null!;
}