using DietManagementSystem.Domain.Common;

namespace DietManagementSystem.Domain.Entities;

public class DietPlan : BaseEntity<Guid>
{
    public string Title { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public float InitialWeight { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public Dietitian Dietitian { get; set; }
    public Guid DietitianId { get; set; }
    public ICollection<DietPlanMeals> DietPlanMeals { get; set; } = new List<DietPlanMeals>();

}