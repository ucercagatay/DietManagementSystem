using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Dtos.User;
using DietManagementSystem.Application.Business.Services.Client;
using MediatR;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public class GetAllClientsCommandHandler : IRequestHandler<GetAllClientsCommand , List<UserBaseResponseDto>>
{
    private readonly IUserService _userService;

    public GetAllClientsCommandHandler(IUserService userService)
    {
        _userService = userService;
    }
    public async Task<List<UserBaseResponseDto>> Handle(GetAllClientsCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.GetAllDietitianUsersAsync(request.DietitianId, request.Skip, request.Take);
        return result;
    }
}