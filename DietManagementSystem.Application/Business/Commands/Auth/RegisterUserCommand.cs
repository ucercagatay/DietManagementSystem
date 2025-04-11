using DietManagementSystem.Application.Business.Common;
using DietManagementSystem.Application.Business.Dtos.Auth;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Auth;

public class RegisterUserCommand : IRequest<RegisterResponseDto>
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
   
}