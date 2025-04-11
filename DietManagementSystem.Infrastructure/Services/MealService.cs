using AutoMapper;
using DietManagementSystem.Application.Business.Dtos.Meal;
using DietManagementSystem.Application.Business.Services.DietPlan;
using DietManagementSystem.Domain.Entities;
using DietManagementSystem.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DietManagementSystem.Infrastructure.Services;

public class MealService:IMealService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    public MealService(ApplicationDbContext context,IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<MealResponseDto> CreateMealAsync(MealCreateDto mealDto)
    {
        var meal = new Meal
        {
            Title = mealDto.Title,
            Description = mealDto.Description,
            StartTime = mealDto.StartTime,
            EndTime = mealDto.EndTime,
        };

        await _context.Meals.AddAsync(meal);
        await _context.SaveChangesAsync();
        var responseDto = _mapper.Map<MealResponseDto>(meal);
        return responseDto;
    }

    public async Task<string> DeleteMealAsync(Guid id)
    {
        var meal = await _context.Meals.FindAsync(id);
        _context.Meals.Remove(meal);
        _context.SaveChangesAsync();
        return "Başarılı";
    }

    public async Task<List<MealResponseDto>> GetAllMealsAsync(int skip, int take)
    {
        var response = new List<MealResponseDto>();
        var meals = await _context.Meals.Skip(skip).Take(take).ToListAsync();
        foreach (var meal in meals)
        {
            var mappedMeal =  _mapper.Map<MealResponseDto>(meal);
            response.Add(mappedMeal);
        }
        return response;
    }

    public async Task<MealResponseDto> GetMealByIdAsync(Guid id)
    {
        var meal = await _context.Meals.FindAsync(id);
        return  _mapper.Map<MealResponseDto>(meal);
    }

    public async Task<MealResponseDto> UpdateMealAsync(Guid id, MealCreateDto mealCreateDto)
    {
        var meal = await _context.Meals.FindAsync(id);
        meal.Title = mealCreateDto.Title;
        meal.Description = mealCreateDto.Description;
        meal.StartTime = mealCreateDto.StartTime;
        meal.EndTime = mealCreateDto.EndTime;
        
        _context.Meals.Update(meal);
        await _context.SaveChangesAsync();

        var responseDto = _mapper.Map<MealResponseDto>(meal);
        return responseDto;
    }
}