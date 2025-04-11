using DietManagementSystem.Application.Business.Commands.Auth;
using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Commands.User;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DietManagementSystem.API.Controllers.Admin;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/[controller]")]
public class UsersController : BaseController
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] CreateUserCommand command, string role)
    {
        command.Role = role;
        var result = await _mediator.Send(command);

        if (!result.Success)
            return Fail(result.Message);

        return Success(result, $"{role} başarıyla kaydedildi.");
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUsersCommand command)
    {
        try
        {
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
            var result = await _mediator.Send(new DeleteUserCommand { Id = id });
            return Success(result, "Kullanıcı başarıyla silindi.");
        }
        catch (Exception e)
        {
            return Fail(e.Message);
        }
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllUsers([FromQuery] GetAllUsersCommand command)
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

    [HttpGet("/get-user-by-id")]
    public async Task<IActionResult> GetUserById([FromQuery] GetUserByIdCommand command)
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