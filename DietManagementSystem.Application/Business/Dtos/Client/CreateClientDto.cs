namespace DietManagementSystem.Application.Business.Dtos.Client;

public class CreateClientDto
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }
    public string Goal { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }
}
