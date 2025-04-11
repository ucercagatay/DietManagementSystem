using System.Text.Json.Serialization;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Domain.Entities;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.DietPlan;

public class DietPlanDietitianCreateCommand : IRequest<DietPlanResponseDto>
{
    public DietPlanCreateDto DietPlanCreateDto { get; set; }
    [JsonIgnore]
    public AppUser? User { get; set; }
}