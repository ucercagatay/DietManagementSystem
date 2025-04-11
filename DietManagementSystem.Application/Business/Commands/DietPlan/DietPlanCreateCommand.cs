using DietManagementSystem.Application.Business.Dtos.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.DietPlan;

public class DietPlanCreateCommand : IRequest<DietPlanResponseDto>
{
    public DietPlanCreateDto DietPlanCreateDto { get; set; }
}