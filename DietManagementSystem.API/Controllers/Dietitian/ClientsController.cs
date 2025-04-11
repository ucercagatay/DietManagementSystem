using System.Security.Claims;
using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DietManagementSystem.API.Controllers.Dietitian;
[Authorize(Roles = "Dietitian")]
[ApiController]
[Route("api/dietitian/[controller]")]
public class ClientsController:BaseController
{
    private readonly IMediator _mediator;
    private readonly UserManager<AppUser> _userManager;

    public ClientsController(IMediator mediator,UserManager<AppUser> userManager)
    {
        _mediator = mediator;
        _userManager = userManager;
    }
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] CreateClientCommand command, string role)
    {
        command.Role = "User";
        var user = await _userManager.GetUserAsync(User);
        command.User = user;
        var result = await _mediator.Send(command);

        if (!result.Success)
            return Fail(result.Message);

        return Success(result, $"{role} başarıyla kaydedildi.");
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateClientCommand command)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            command.Dietitian = user;
            var result = await _mediator.Send(command);
            return Success(result, "Kullanıcı başarıyla güncellendi.");
        }
        catch (Exception e)
        {
            return Fail(e.Message);
        }
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        try
        {
            var result = await _mediator.Send(new DeleteClientCommand() { Id = id });
            return Success(result, "Kullanıcı başarıyla silindi.");
        }
        catch (Exception e)
        {
            return Fail(e.Message);
        }
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllUsers([FromQuery] GetAllClientsCommand command)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            command.DietitianId = user.Id;
            var result = await _mediator.Send(command);
            return Success(result);
        }
        catch (Exception e)
        {
            return Fail(e.Message);

        }
    }

    [HttpGet("get-by-id")]
    public async Task<IActionResult> GetUserById([FromQuery] GetClientByIdCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result);

        }
        catch (Exception e)
        {
            return Fail(e.Message);
        }
    }
}