namespace DietManagementSystem.Domain.Entities;

public class DietPlanMeals
{
    public Guid DietPlanId { get; set; }
    public DietPlan DietPlan { get; set; }
    public Guid MealId { get; set; }
    public Meal Meal { get; set; }
    
}