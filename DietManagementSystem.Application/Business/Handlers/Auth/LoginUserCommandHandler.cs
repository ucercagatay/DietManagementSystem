using DietManagementSystem.Application.Business.Commands.Auth;
using DietManagementSystem.Application.Business.Dtos.Auth;
using DietManagementSystem.Application.Business.Services.Auth;
using DietManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DietManagementSystem.Application.Business.Handlers.Auth;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginResponseDto>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IAuthService _authService;

    public LoginUserCommandHandler(UserManager<AppUser> userManager, IAuthService authService)
    {
        _userManager = userManager;
        _authService = authService;
    }

    public async Task<LoginResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            return new LoginResponseDto()
            {
                Success = false,
                Message = "Invalid credentials"
            };
        }

        var roles = await _userManager.GetRolesAsync(user);
        var token = await _authService.GenerateTokenAsync(user.Id, user.Email!, roles);

        return new LoginResponseDto()
        {
            Success = true,
            Token = token,
            Email = user.Email!,
            Roles = roles.ToList()
        };
    }
}