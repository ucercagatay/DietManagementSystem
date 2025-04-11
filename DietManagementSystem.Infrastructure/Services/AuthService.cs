using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DietManagementSystem.Application.Business.Dtos.Auth;
using DietManagementSystem.Application.Business.Services.Auth;
using DietManagementSystem.Domain.Entities;
using DietManagementSystem.Infrastructure.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DietManagementSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly JwtSettings _jwtSettings;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AuthService(IOptions<JwtSettings> jwtSettings,UserManager<AppUser> userManager,RoleManager<IdentityRole> roleManager)
    {
        _jwtSettings = jwtSettings.Value;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public Task<string> GenerateTokenAsync(string userId, string email, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email),
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes),
            signingCredentials: creds
        );

        return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
    }
    public async Task<RegisterResponseDto> RegisterUserAsync(AppUser user,string password, string role)
    {


        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            return new RegisterResponseDto
            {
                Email = user.Email,
                Message = string.Join(" | ", result.Errors.Select(e => e.Description))
            };
        }

        var roleExists = await _roleManager.RoleExistsAsync(role);
        if (!roleExists)
        {
            await _roleManager.CreateAsync(new IdentityRole(role));
        }

        await _userManager.AddToRoleAsync(user, role);

        return new RegisterResponseDto
        {
            Email = user.Email,
            UserId = user.Id,
            Roles = new List<string> { role },
            Message = "Kayıt başarılı"
        };
    }
}