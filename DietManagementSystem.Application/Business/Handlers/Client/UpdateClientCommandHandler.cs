using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Application.Business.Services.Auth;
using DietManagementSystem.Application.Business.Services.Client;
using DietManagementSystem.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public class UpdateClientCommandHandler : IRequestHandler<UpdateClientCommand , UserBaseResponseDto>
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;
    private readonly ApplicationDbContext _context;
    public UpdateClientCommandHandler(IUserService userService,IAuthService authService,ApplicationDbContext context)
    {
        _userService = userService;
        _authService = authService;
        _context = context;
    }
    public async Task<UserBaseResponseDto> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
    {
        
        var result = await _userService.UpdateClientAsync(request);
        return result;
    }
}