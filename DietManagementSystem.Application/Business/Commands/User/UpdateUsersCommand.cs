using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class UpdateUsersCommand : IRequest<string>
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public int Age { get; set; }
}