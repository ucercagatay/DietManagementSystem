using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.DietPlan;

public class DietPlanGetByIdCommandHandler : IRequestHandler<DietPlanGetByIdCommand , DietPlanResponseDto>
{
    private readonly IDietPlanService _dietPlanService;

    public DietPlanGetByIdCommandHandler(IDietPlanService dietPlanService)
    {
        _dietPlanService = dietPlanService;
    }

    public async Task<DietPlanResponseDto> Handle(DietPlanGetByIdCommand request, CancellationToken cancellationToken)
    {
        var result = await _dietPlanService.GetDietPlanByIdAsync(request.Id);
        return result;
    }
}