using DietManagementSystem.Application.Business.Dtos.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.DietPlan;

public class DietPlanUpdateCommand : IRequest<DietPlanResponseDto>
{
    public Guid Id { get; set; }
    public DietPlanCreateDto DietPlanCreateDto { get; set; }
}