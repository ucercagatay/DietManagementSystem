using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class DeleteUserCommand : IRequest<string>
{
    public Guid Id { get; set; }
}