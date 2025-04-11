using System.Text.Json.Serialization;
using DietManagementSystem.Domain.Entities;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.User;

public class UpdateUsersCommand : IRequest<string>
{
    public string UserId { get; set; }
    public string Email { get; set; } = null!;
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