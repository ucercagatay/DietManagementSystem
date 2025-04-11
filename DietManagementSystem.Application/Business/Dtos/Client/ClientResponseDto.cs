using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Domain.Entities;

namespace DietManagementSystem.Application.Business.Dtos.Client;

public class ClientResponseDto:UserBaseResponseDto
{
    public int Age { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }
    public Domain.Entities.Dietitian Dietitian { get; set; }
    public Guid DietitianId { get; set; }
    public Guid ClientId { get; set; }
}