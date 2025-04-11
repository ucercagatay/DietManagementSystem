using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.DietPlan;

public class UserDietPlanHandler : IRequestHandler<UserDietPlanGetCommand,List<DietPlanResponseDto>>
{
    private readonly IDietPlanService _dietPlanService;

    public UserDietPlanHandler(IDietPlanService dietPlanService)
    {
        _dietPlanService = dietPlanService;
    }
    public async Task<List<DietPlanResponseDto>> Handle(UserDietPlanGetCommand request, CancellationToken cancellationToken)
    {
        var result = await _dietPlanService.GetUserAllDietPlan(request.User.Id);
        return result;
    }
}