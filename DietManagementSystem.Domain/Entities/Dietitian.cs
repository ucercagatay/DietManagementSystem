using DietManagementSystem.Domain.Common;

namespace DietManagementSystem.Domain.Entities;

public class Dietitian : BaseEntity<Guid>
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; }
    public string Profession { get; set; } = null!;
    public string Bio { get; set; } = null!;
    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<DietPlan> DietPlans { get; set; } = new List<DietPlan>();

}