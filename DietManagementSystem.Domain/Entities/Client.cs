using DietManagementSystem.Domain.Common;

namespace DietManagementSystem.Domain.Entities;

public class Client : BaseEntity<Guid>
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;
    public int Age { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }

    public Guid DietitianId { get; set; }
    public Dietitian Dietitian { get; set; } = null!;

    public ICollection<DietPlan> DietPlans { get; set; } = new List<DietPlan>();
}