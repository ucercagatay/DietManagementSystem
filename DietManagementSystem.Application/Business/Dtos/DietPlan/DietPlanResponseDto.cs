using DietManagementSystem.Application.Business.Dtos.Meal;

namespace DietManagementSystem.Application.Business.Dtos.DietPlan;

public class DietPlanResponseDto
{
    public string Title { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public float InitialWeight { get; set; }
    public Guid DietitianId { get; set; }
    public List<MealResponseDto> Meals { get; set; }
}