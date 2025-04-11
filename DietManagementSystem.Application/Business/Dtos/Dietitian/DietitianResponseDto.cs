using DietManagementSystem.Application.Business.Dtos.User;

namespace DietManagementSystem.Application.Business.Dtos.Dietitian;

public class DietitianResponseDto : UserBaseResponseDto
{
    public Guid DietitianId { get; set; }
    public string Profession { get; set; } = null!;
    public string Bio { get; set; } = null!;
}