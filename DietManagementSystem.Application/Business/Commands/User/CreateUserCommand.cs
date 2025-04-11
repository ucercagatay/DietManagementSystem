using DietManagementSystem.Application.Business.Dtos.Auth;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class CreateUserCommand : IRequest<RegisterResponseDto>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Role { get; set; } = "User";
    public int? Age { get; set; }
    public float? Height { get; set; }
    public float? Weight { get; set; }
    public Guid? DietitanId { get; set; }
    public string? Profession { get; set; }
    public string? Bio { get; set; }
}