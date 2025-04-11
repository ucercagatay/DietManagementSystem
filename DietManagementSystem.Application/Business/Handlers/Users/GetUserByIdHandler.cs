using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Application.Business.Services.Client;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdCommand ,UserBaseResponseDto>
{
    private readonly IUserService _userService;

    public GetUserByIdHandler(IUserService userService)
    {
        _userService = userService;
    }
    public async Task<UserBaseResponseDto> Handle(GetUserByIdCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.GetUserByIdAsync(request.UserId);
        return result;
    }
}