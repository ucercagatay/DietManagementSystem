using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.DietPlan;

public class DietPlanGetAllCommandHandler : IRequestHandler<DietPlanGetAllCommand , List<DietPlanResponseDto>>
{
    private readonly IDietPlanService _dietPlanService;

    public DietPlanGetAllCommandHandler(IDietPlanService dietPlanService)
    {
        _dietPlanService = dietPlanService;
    }

    public async Task<List<DietPlanResponseDto>> Handle(DietPlanGetAllCommand request, CancellationToken cancellationToken)
    {
        var result = await _dietPlanService.GetAllDietPlanAsync(request.Skip,request.Take);
        return result;
    }
}