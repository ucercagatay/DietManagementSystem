namespace DietManagementSystem.Application.Business.Dtos.Auth;

public class LoginResponseDto
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? Email { get; set; }
    public List<string>? Roles { get; set; }
    public string? Message { get; set; }
}