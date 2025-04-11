using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Common;
using DietManagementSystem.Application.Business.Dtos.Auth;
using DietManagementSystem.Application.Business.Services.Auth;
using DietManagementSystem.Application.Business.Services.Client;
using DietManagementSystem.Domain.Entities;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, RegisterResponseDto>
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;

    public CreateUserCommandHandler(IUserService userService,IAuthService authService)
    {
        _userService = userService;
        _authService = authService;
    }
    public async Task<RegisterResponseDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new AppUser()
        {
            FullName = request.FirstName + request.LastName,
            Email = request.Email,
            UserName = request.Email
        };
        var result = await _authService.RegisterUserAsync(user,request.Password,request.Role);
        if (request.Role == "Dietitian")
        {
            var dietitian = new Dietitian()
            {
                UserId = result.UserId,
                Bio = request.Bio,
                Profession = request.Profession
            };
            await _userService.CreateUserAsync(result.UserId, request.Role, dietitian, null);
            return result;
        }

        var client = new Domain.Entities.Client()
        {
            UserId = result.UserId,
            DietitianId = request.DietitanId.Value,
            Height = request.Height.Value,
            Weight = request.Weight.Value,
            Age = request.Age.Value
        };
        await _userService.CreateUserAsync(result.UserId, request.Role, null, client);
        return result;
    }
}