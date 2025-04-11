using MediatR;

namespace DietManagementSystem.Application.Business.Commands;

public class MealDeleteCommand : IRequest<string>
{
    public Guid Id { get; set; } 
}