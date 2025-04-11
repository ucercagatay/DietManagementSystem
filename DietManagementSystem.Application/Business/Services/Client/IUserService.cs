using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Commands.User;
using DietManagementSystem.Application.Business.Dtos.Client;
using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Domain.Entities;
namespace DietManagementSystem.Application.Business.Services.Client;

public interface IUserService
{
    Task CreateUserAsync(string userId, string role, Dietitian? dietitian, Domain.Entities.Client? client);
    Task<string> DeleteUserAsync(Guid clientId);
    Task<string> UpdateUserAsync(UpdateUsersCommand command);
    Task<UserBaseResponseDto> UpdateClientAsync(UpdateClientCommand command);
    Task<List<UserBaseResponseDto>> GetAllUsersAsync(int skip , int take);
    Task<List<UserBaseResponseDto>> GetAllDietitianUsersAsync(string dietitianId,int skip , int take);
    Task<UserBaseResponseDto> GetUserByIdAsync(string id);
}