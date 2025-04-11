using DietManagementSystem.Application.Business.Dtos.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.DietPlan;

public class DietPlanGetByIdCommand : IRequest<DietPlanResponseDto>
{
    public Guid Id { get; set; }
}