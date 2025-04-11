namespace DietManagementSystem.Application.Business.Dtos.Auth;

public class RegisterResponseDto
{
    public string Email { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public string? Message { get; set; }
    public bool Success { get; set; }
}