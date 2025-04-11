using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.DietPlan;

public class DietPlanCreateCommandHandler : IRequestHandler<DietPlanCreateCommand , DietPlanResponseDto>
{
    private readonly IDietPlanService _dietPlanService;

    public DietPlanCreateCommandHandler(IDietPlanService dietPlanService)
    {
        _dietPlanService = dietPlanService;
    }

    public async Task<DietPlanResponseDto> Handle(DietPlanCreateCommand request, CancellationToken cancellationToken)
    {
        var result = await _dietPlanService.CreateDietPlanAsync(request.DietPlanCreateDto);
        return result;
    }
}