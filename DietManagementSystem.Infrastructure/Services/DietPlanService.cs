using AutoMapper;
using DietManagementSystem.Application.Business.Dtos.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using DietManagementSystem.Domain.Entities;
using DietManagementSystem.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DietManagementSystem.Infrastructure.Services;

public class DietPlanService:IDietPlanService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public DietPlanService(ApplicationDbContext context,IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<DietPlanResponseDto> CreateDietPlanAsync(DietPlanCreateDto dietPlanCreateDto)
    {
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                var dietPlan = new DietPlan()
                {
                    ClientId = dietPlanCreateDto.ClientId,
                    DietitianId = dietPlanCreateDto.DietitianId,
                    Title = dietPlanCreateDto.Title,
                    InitialWeight = dietPlanCreateDto.InitialWeight,
                    StartDate = dietPlanCreateDto.StartDate,
                    EndDate = dietPlanCreateDto.EndDate
                };
                _context.DietPlans.Add(dietPlan);
                await _context.SaveChangesAsync();
                foreach (var mealId in dietPlanCreateDto.MealIds)
                {
                    var dietPlanMeal = new DietPlanMeals()
                    {
                        DietPlanId = dietPlan.Id,
                        MealId = mealId
                    };
                    await _context.DietPlanMeals.AddAsync(dietPlanMeal);
                }
                await _context.SaveChangesAsync();
                transaction.Commit();
                dietPlan.DietPlanMeals =
                    await _context.DietPlanMeals.Include(x=> x.Meal).Where(x => x.DietPlanId == dietPlan.Id).ToListAsync();
                return _mapper.Map<DietPlanResponseDto>(dietPlan);
            }
            catch (Exception e)
            {
                transaction.Rollback();
                throw new Exception(e.Message);
            }
        }
    }

    public async Task<DietPlanResponseDto> UpdateDietPlanAsync(Guid id, DietPlanCreateDto dietPlanCreateDto)
    {
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                var dietPlan = await _context.DietPlans.Include(x => x.DietPlanMeals).ThenInclude(x=> x.Meal)
                    .FirstOrDefaultAsync(x => x.Id == id);
                dietPlan.Title = dietPlanCreateDto.Title;
                dietPlan.EndDate = dietPlanCreateDto.EndDate;
                dietPlan.StartDate = dietPlanCreateDto.StartDate;
                dietPlan.DietitianId = dietPlanCreateDto.DietitianId;
                dietPlan.ClientId = dietPlanCreateDto.ClientId;
                dietPlan.InitialWeight = dietPlanCreateDto.InitialWeight;
                _context.DietPlans.Update(dietPlan);
                await _context.SaveChangesAsync();
                _context.DietPlanMeals.RemoveRange(dietPlan.DietPlanMeals);
                foreach (var mealId in dietPlanCreateDto.MealIds)
                {
                    var dietPlanMeal = new DietPlanMeals()
                    {
                        DietPlanId = dietPlan.Id,
                        MealId = mealId
                    };
                    await _context.DietPlanMeals.AddAsync(dietPlanMeal);
                }

                await _context.SaveChangesAsync();
                transaction.Commit();
                return _mapper.Map<DietPlanResponseDto>(dietPlan);

            }
            catch (Exception e)
            {
                transaction.Rollback();
                throw new Exception(e.Message);
            }
        }
    }

    public async Task<DietPlanResponseDto> GetDietPlanByIdAsync(Guid id)
    {
        var dietPlan = await _context.DietPlans.Include(x=> x.DietPlanMeals).ThenInclude(x=> x.Meal).FirstOrDefaultAsync(x=> x.Id == id);
        return _mapper.Map<DietPlanResponseDto>(dietPlan);

    }

    public async Task<List<DietPlanResponseDto>> GetUserAllDietPlan(string userId)
    {
        var response = new List<DietPlanResponseDto>();
        var user = await _context.Users.Include(x => x.ClientProfile).FirstOrDefaultAsync(x => x.Id == userId);
        var dietPlans = await _context.DietPlans.Where(x => x.ClientId == user.ClientProfile.Id)
            .Include(x => x.DietPlanMeals).ThenInclude(x => x.Meal).ToListAsync();
        foreach (var dietPlan in dietPlans)
        {
            var mappedDietPlan = _mapper.Map<DietPlanResponseDto>(dietPlan);
            response.Add(mappedDietPlan);
        }

        return response;
    }

    public async Task<List<DietPlanResponseDto>> GetAllDietPlanAsync(int skip, int take)
    {
        var response = new List<DietPlanResponseDto>();
        var dietPlans = await _context.DietPlans.Include(x=>x.DietPlanMeals).ThenInclude(x=>x.Meal).ToListAsync();
        foreach (var dietPlan in dietPlans)
        {
           var mappedDietPlan =  _mapper.Map<DietPlanResponseDto>(dietPlan);
           response.Add(mappedDietPlan);
        }

        return response;
    }

    public async Task<List<DietPlanResponseDto>> GetAllDietitianDietPlanAsync(string userId,int skip, int take)
    {
        var response = new List<DietPlanResponseDto>();
        var user = await _context.Users.Include(x => x.DietitianProfile).FirstOrDefaultAsync(x => x.Id == userId);
        var dietPlans = await _context.DietPlans.Include(x=>x.DietPlanMeals).ThenInclude(x=>x.Meal).Where(x=> x.DietitianId == user.DietitianProfile.Id).ToListAsync();
        foreach (var dietPlan in dietPlans)
        {
            var mappedDietPlan =  _mapper.Map<DietPlanResponseDto>(dietPlan);
            response.Add(mappedDietPlan);
        }

        return response;
    }

    public async Task<string> DeleteDietPlanAsync(Guid id)
    {
        var dietPlan = await _context.DietPlans.FindAsync(id);
        _context.DietPlans.Remove(dietPlan);
        await _context.SaveChangesAsync();
        return "Başarılı";
    }
}