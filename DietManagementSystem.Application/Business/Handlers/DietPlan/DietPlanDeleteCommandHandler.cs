using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.DietPlan;

public class DietPlanDeleteCommandHandler : IRequestHandler<DietPlanDeleteCommand , string>
{
    private readonly IDietPlanService _dietPlanService;

    public DietPlanDeleteCommandHandler(IDietPlanService dietPlanService)
    {
        _dietPlanService = dietPlanService;
    }

    public async Task<string> Handle(DietPlanDeleteCommand request, CancellationToken cancellationToken)
    {
        var result = await _dietPlanService.DeleteDietPlanAsync(request.Id);
        return result;    }
}