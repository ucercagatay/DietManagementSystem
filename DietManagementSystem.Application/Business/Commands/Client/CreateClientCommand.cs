using System.Text.Json.Serialization;
using DietManagementSystem.Application.Business.Dtos.Auth;
using DietManagementSystem.Domain.Entities;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class CreateClientCommand : IRequest<RegisterResponseDto>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Role { get; set; } = "User";
    public int Age { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }
    [JsonIgnore]
    public AppUser User { get; set; }
}