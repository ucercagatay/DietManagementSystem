using MediatR;
using DietManagementSystem.Application.Business.Dtos.Auth;
namespace DietManagementSystem.Application.Business.Commands.Auth;

public class LoginUserCommand : IRequest<LoginResponseDto>
{
    public string Email { get; set; }
    public string Password { get; set; }
}