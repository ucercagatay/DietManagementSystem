using DietManagementSystem.Application.Business.Dtos.User;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class GetClientByIdCommand: IRequest<UserBaseResponseDto>
{
    public string UserId { get; set; }
}
