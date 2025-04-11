using MediatR;

namespace DietManagementSystem.Application.Business.Commands.DietPlan;

public class DietPlanDeleteCommand : IRequest<string>
{
    public Guid Id { get; set; }
}