using System.Text.Json.Serialization;
using DietManagementSystem.Application.Business.Dtos.User;
using MediatR;

namespace DietManagementSystem.Application.Business.Commands.Client;

public class GetAllClientsCommand : IRequest<List<UserBaseResponseDto>>
{
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = 10;
    public string? DietitianId { get; set; }
}