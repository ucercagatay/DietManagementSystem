using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Application.Business.Services.Client;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public class GetClientByIdCommandHandler : IRequestHandler<GetClientByIdCommand , UserBaseResponseDto>
{
    private readonly IUserService _userService;

    public GetClientByIdCommandHandler(IUserService userService)
    {
        _userService = userService;
    }
    public async Task<UserBaseResponseDto> Handle(GetClientByIdCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.GetUserByIdAsync(request.UserId);
        return result;
    }
}