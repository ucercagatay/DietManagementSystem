using System.Text.Json.Serialization;
using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Domain.Entities;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class UpdateClientCommand : IRequest<UserBaseResponseDto>
{
    public Guid ClientId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Role { get; set; } = "User";
    public int Age { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }
    [JsonIgnore]
    public Guid? DietitianId { get; set; }
    [JsonIgnore] public AppUser? Dietitian { get; set; }
}