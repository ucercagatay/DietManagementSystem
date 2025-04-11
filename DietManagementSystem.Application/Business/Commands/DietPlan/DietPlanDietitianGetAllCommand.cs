using System.Text.Json.Serialization;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Domain.Entities;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.DietPlan;

public class DietPlanDietitianGetAllCommand : IRequest<List<DietPlanResponseDto>>
{
    public int Skip { get; set; }
    public int Take { get; set; }
    public string? UserId { get; set; }
}