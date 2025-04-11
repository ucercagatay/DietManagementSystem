using System.Text.Json.Serialization;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace DietManagementSystem.Application.Business.Commands.DietPlan;

public class UserDietPlanGetCommand : IRequest<List<DietPlanResponseDto>>
{
    [JsonIgnore]
    [BindNever]
    public AppUser User { get; set; }
}