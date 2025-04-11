using DietManagementSystem.Application.Business.Commands.Auth;
using DietManagementSystem.Application.Business.Dtos.Auth;
using DietManagementSystem.Application.Business.Services.Auth;
using DietManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DietManagementSystem.Application.Business.Handlers.Auth;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterResponseDto>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public RegisterUserCommandHandler(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<RegisterResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = new AppUser
        {
            FullName = request.FullName,
            UserName = request.Email,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return new RegisterResponseDto
            {
                Email = request.Email,
                Message = string.Join(" | ", result.Errors.Select(e => e.Description)),
                Success = false
            };
        }

        var roleExists = await _roleManager.RoleExistsAsync(request.Role);
        if (!roleExists)
        {
            await _roleManager.CreateAsync(new IdentityRole(request.Role));
        }

        await _userManager.AddToRoleAsync(user, request.Role);

        return new RegisterResponseDto
        {
            Email = user.Email!,
            UserId = user.Id,
            Roles = new List<string> { request.Role },
            Message = "Kayıt başarılı",
            Success = true
        };
    }
}