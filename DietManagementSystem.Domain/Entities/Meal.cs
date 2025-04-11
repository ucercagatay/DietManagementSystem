using DietManagementSystem.Domain.Common;

namespace DietManagementSystem.Domain.Entities;

public class Meal : BaseEntity<Guid>
{
    public string Title { get; set; } = null!;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Description { get; set; } = null!;
    public ICollection<DietPlanMeals> DietPlanMeals { get; set; } = new List<DietPlanMeals>();

}