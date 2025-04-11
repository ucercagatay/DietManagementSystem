using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Common;
using DietManagementSystem.Application.Business.Services.Client;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public partial class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, string>
{
    private readonly IUserService _userService;

    public DeleteUserCommandHandler(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<string> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.DeleteUserAsync(request.Id);
        return result;
    }
}
