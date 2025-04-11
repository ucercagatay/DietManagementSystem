using DietManagementSystem.Application.Business.Dtos.DietPlan;

namespace DietManagementSystem.Application.Business.Services.DietPlan;

public interface IDietPlanService
{
    Task<DietPlanResponseDto> CreateDietPlanAsync(DietPlanCreateDto dietPlanCreateDto);
    Task<DietPlanResponseDto> UpdateDietPlanAsync(Guid id,DietPlanCreateDto dietPlanCreateDto);
    Task<DietPlanResponseDto> GetDietPlanByIdAsync(Guid id);
    Task<List<DietPlanResponseDto>> GetUserAllDietPlan(string userId);
    Task<List<DietPlanResponseDto>> GetAllDietPlanAsync(int skip , int take);
    Task<List<DietPlanResponseDto>> GetAllDietitianDietPlanAsync(string userId,int skip , int take);
    Task<string> DeleteDietPlanAsync(Guid id);
}