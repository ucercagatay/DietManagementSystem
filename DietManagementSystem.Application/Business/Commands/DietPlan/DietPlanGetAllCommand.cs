using DietManagementSystem.Application.Business.Dtos.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.DietPlan;

public class DietPlanGetAllCommand : IRequest<List<DietPlanResponseDto>>
{
    public int Skip { get; set; }
    public int Take { get; set; }
}