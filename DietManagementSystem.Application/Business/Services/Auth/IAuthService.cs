using DietManagementSystem.Application.Business.Dtos.Auth;
using DietManagementSystem.Domain.Entities;

namespace DietManagementSystem.Application.Business.Services.Auth;

public interface IAuthService
{
    Task<string> GenerateTokenAsync(string userId, string email, IList<string> roles);
    Task<RegisterResponseDto> RegisterUserAsync(AppUser user, string password, string role);

}