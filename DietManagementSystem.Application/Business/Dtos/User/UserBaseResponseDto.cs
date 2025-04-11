using System.Text.Json.Serialization;
using DietManagementSystem.Application.Business.Dtos.Client;
using DietManagementSystem.Application.Business.Dtos.Dietitian;

namespace DietManagementSystem.Application.Business.Dtos.User;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(ClientResponseDto), "client")]
[JsonDerivedType(typeof(DietitianResponseDto), "dietitian")]
public class UserBaseResponseDto
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
}