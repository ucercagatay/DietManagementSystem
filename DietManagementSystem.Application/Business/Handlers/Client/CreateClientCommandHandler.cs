using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Dtos.Auth;
using DietManagementSystem.Application.Business.Services.Auth;
using DietManagementSystem.Application.Business.Services.Client;
using DietManagementSystem.Domain.Entities;
using DietManagementSystem.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand,RegisterResponseDto>
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;
    private readonly ApplicationDbContext _context;
    public CreateClientCommandHandler(IUserService userService,IAuthService authService,ApplicationDbContext context)
    {
        _userService = userService;
        _authService = authService;
        _context = context;
    }
    public async Task<RegisterResponseDto> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        var user = new AppUser()
        {
            FullName = request.FirstName + request.LastName,
            Email = request.Email,
            UserName = request.Email
        };
        var result = await _authService.RegisterUserAsync(user,request.Password,request.Role);
        var dietitian = await _context.Users.Include(x => x.DietitianProfile).FirstOrDefaultAsync();
        var client = new Domain.Entities.Client()
        {
            UserId = result.UserId,
            Height = request.Height,
            Weight = request.Weight,
            Age = request.Age,
            DietitianId = dietitian.DietitianProfile.Id
        };
        await _userService.CreateUserAsync(result.UserId, request.Role, null, client);
        return result;
    }
}