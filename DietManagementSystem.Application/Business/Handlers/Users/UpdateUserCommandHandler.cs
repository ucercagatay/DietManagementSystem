using DietManagementSystem.Application.Business.Commands.User;
using DietManagementSystem.Application.Business.Services.Client;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Users;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUsersCommand , string>
{
    private readonly IUserService _userService;

    public UpdateUserCommandHandler(IUserService userService)
    {
        _userService = userService;
    }
    public  async Task<string> Handle(UpdateUsersCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateUserAsync(request);
        return result;
    }
}