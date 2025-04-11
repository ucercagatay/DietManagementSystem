using System.Text.Json.Serialization;
using DietManagementSystem.Domain.Entities;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class DeleteClientCommand : IRequest<string>
{
    public Guid Id { get; set; }
    [JsonIgnore]
    public AppUser Dietitian { get; set; }

}