using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using DietManagementSystem.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DietManagementSystem.Application.Business.Handlers.DietPlan;

public class DietPlanDietitianCreateCommandHandler : IRequestHandler<DietPlanDietitianCreateCommand , DietPlanResponseDto>
{
    private readonly IDietPlanService _dietPlanService;
    private readonly ApplicationDbContext _context;

    public DietPlanDietitianCreateCommandHandler(IDietPlanService dietPlanService,ApplicationDbContext context)
    {
        _dietPlanService = dietPlanService;
        _context = context;
    }

    public async Task<DietPlanResponseDto> Handle(DietPlanDietitianCreateCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.Include(x => x.DietitianProfile).FirstOrDefaultAsync(x => x.Id == request.User.Id);
        var dietitianId = user.DietitianProfile.Id;
        request.DietPlanCreateDto.DietitianId = dietitianId;
        return await _dietPlanService.CreateDietPlanAsync(request.DietPlanCreateDto);
    }
}