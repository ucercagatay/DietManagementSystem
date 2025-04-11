namespace DietManagementSystem.Application.Business.Dtos.DietPlan;

public class DietPlanCreateDto
{
    public string Title { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public float InitialWeight { get; set; }
    public Guid ClientId { get; set; }
    public Guid DietitianId { get; set; }
    public List<Guid> MealIds { get; set; }
}