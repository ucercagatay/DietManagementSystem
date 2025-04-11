using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Dtos.Client;
using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Application.Business.Services.Client;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public class GetAllUsersHandler : IRequestHandler<GetAllUsersCommand , List<UserBaseResponseDto>>
{
    private readonly IUserService _userService;

    public GetAllUsersHandler(IUserService userService)
    {
        _userService = userService;
    }
    public async Task<List<UserBaseResponseDto>> Handle(GetAllUsersCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.GetAllUsersAsync(request.Skip , request.Take);
        return result;
    }
}