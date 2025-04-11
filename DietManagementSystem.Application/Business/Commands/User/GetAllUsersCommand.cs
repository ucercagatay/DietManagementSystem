using DietManagementSystem.Application.Business.Dtos.Client;
using DietManagementSystem.Application.Business.Dtos.User;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class GetAllUsersCommand : IRequest<List<UserBaseResponseDto>>
{
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = 10;
}