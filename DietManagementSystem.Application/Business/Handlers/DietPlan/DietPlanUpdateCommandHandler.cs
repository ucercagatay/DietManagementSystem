using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.DietPlan;

public class DietPlanUpdateCommandHandler : IRequestHandler<DietPlanUpdateCommand , DietPlanResponseDto>
{
    private readonly IDietPlanService _dietPlanService;

    public DietPlanUpdateCommandHandler(IDietPlanService dietPlanService)
    {
        _dietPlanService = dietPlanService;
    }

    public async Task<DietPlanResponseDto> Handle(DietPlanUpdateCommand request, CancellationToken cancellationToken)
    {
        var result = await _dietPlanService.UpdateDietPlanAsync(request.Id,request.DietPlanCreateDto);
        return result;    }
}