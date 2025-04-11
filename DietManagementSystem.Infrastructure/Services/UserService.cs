using AutoMapper;
using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Commands.User;
using DietManagementSystem.Application.Business.Common;
using DietManagementSystem.Application.Business.Dtos.Client;
using DietManagementSystem.Application.Business.Dtos.Dietitian;
using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Application.Business.Services.Client;
using DietManagementSystem.Domain.Entities;
using DietManagementSystem.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DietManagementSystem.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<AppUser> _userManager;

    public UserService(ApplicationDbContext context,IMapper mapper,UserManager<AppUser> userManager)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;

    }

    public async Task CreateUserAsync(string userId,string role,Dietitian? dietitian,Client? client)
    {
        if (role == "User" && client != null)
        {
            await _context.Clients.AddAsync(client);
            await _context.SaveChangesAsync();
        }
        else if (role == "Dietitian" && dietitian != null)
        {
           
            await _context.Dietitians.AddAsync(dietitian);
            await _context.SaveChangesAsync();
        }
        
    }

    public async Task<string> DeleteUserAsync(Guid clientId)
    {
        var client = await _context.Clients.FindAsync(clientId);
        if (client == null)
            return "User not found";

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        return "User deleted successfully.";
    }
    public async Task<string> UpdateUserAsync(UpdateUsersCommand command)
    {
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                var user = await _context.Users.Include(x => x.ClientProfile).Include(x => x.DietitianProfile).FirstOrDefaultAsync(x=> x.Id == command.UserId);
                user.FullName = $"{command.FirstName} {command.LastName}";
                user.Email = command.Email;
                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, command.Role);
                await _userManager.UpdateAsync(user);
                if (user.ClientProfile != null)
                {
                    user.ClientProfile.Age = command.Age.Value;
                    user.ClientProfile.Height = command.Height.Value;
                    user.ClientProfile.Weight = command.Weight.Value;
                    user.ClientProfile.DietitianId = command.DietitanId.Value;
                    _context.Clients.Update(user.ClientProfile);
                }
                if (user.DietitianProfile != null)
                {
                    user.DietitianProfile.Profession = command.Profession;
                    user.DietitianProfile.Bio = command.Bio;
                    _context.Dietitians.Update(user.DietitianProfile);
                }

                await _context.SaveChangesAsync();
                transaction.Commit();
                return "User updated successfully.";
            }
            catch (Exception e)
            {
                transaction.Rollback();
                throw new Exception(e.Message);
            }
        }
    }

    public async Task<UserBaseResponseDto> UpdateClientAsync(UpdateClientCommand command)
    {
        var client = await _context.Clients.Include(x=> x.User).FirstOrDefaultAsync(x=> x.Id == command.ClientId);
        var dietitian = await _context.Dietitians.FirstOrDefaultAsync(x => x.UserId == command.Dietitian.Id);
        if (client.DietitianId != dietitian.Id)
        {
            throw new Exception( "Bu kullanıcıyı düzenleme yetkiniz yok");
        }

        client.User.FullName = $"{command.FirstName} {command.LastName}";
        _context.Users.Update(client.User);
        await _context.SaveChangesAsync();
        client.Age = command.Age;
        client.Height = command.Height;
        client.Weight = command.Weight;
        client.DietitianId = dietitian.Id;
        _context.Clients.Update(client);
        await _context.SaveChangesAsync();
        return _mapper.Map<ClientResponseDto>(client.User);
    }

    public async Task<List<UserBaseResponseDto>> GetAllUsersAsync(int skip , int take)
    {
        var users = await _context.Users
            .Include(c => c.ClientProfile)
            .Include(c => c.DietitianProfile)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        var result = new List<UserBaseResponseDto>();

        foreach (var user in users)
        {
            if (user.ClientProfile != null)
            {
                result.Add(_mapper.Map<ClientResponseDto>(user));
            }
            else if (user.DietitianProfile != null)
            {
                result.Add(_mapper.Map<DietitianResponseDto>(user));
            }
        }

        return result;
    }

    public async Task<List<UserBaseResponseDto>> GetAllDietitianUsersAsync(string dietitianId, int skip, int take)
    {
        var dietitian = await _context.Dietitians.FirstOrDefaultAsync(x => x.UserId == dietitianId);
        var users = await _context.Users
            .Include(c => c.ClientProfile)
            .Where(x=> x.ClientProfile != null && x.ClientProfile.DietitianId == dietitian.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        var result = new List<UserBaseResponseDto>();

        foreach (var user in users)
        {
            if (user.ClientProfile != null)
            {
                result.Add(_mapper.Map<ClientResponseDto>(user));
            }
            else if (user.DietitianProfile != null)
            {
                result.Add(_mapper.Map<DietitianResponseDto>(user));
            }
        }

        return result;
    }

    public async Task<UserBaseResponseDto> GetUserByIdAsync(string id)
    {
        var result = new UserBaseResponseDto();
        var user = await _context.Users
            .Include(c => c.ClientProfile)
            .Include(c=> c.DietitianProfile)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (user.ClientProfile != null)
        {
            result = _mapper.Map<ClientResponseDto>(user);
        }
        else if (user.DietitianProfile != null)
        {
            result = _mapper.Map<DietitianResponseDto>(user);
        }

        return result;
    }
}