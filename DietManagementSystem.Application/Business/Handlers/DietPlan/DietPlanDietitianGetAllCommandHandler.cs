using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.DietPlan;

public class DietPlanDietitianGetAllCommandHandler : IRequestHandler<DietPlanDietitianGetAllCommand , List<DietPlanResponseDto>>
{
    private readonly IDietPlanService _dietPlanService;

    public DietPlanDietitianGetAllCommandHandler(IDietPlanService dietPlanService)
    {
        _dietPlanService = dietPlanService;
    }

    public async Task<List<DietPlanResponseDto>> Handle(DietPlanDietitianGetAllCommand request, CancellationToken cancellationToken)
    {
        var result = await _dietPlanService.GetAllDietitianDietPlanAsync(request.UserId,request.Skip,request.Take);
        return result;
    }
    
}