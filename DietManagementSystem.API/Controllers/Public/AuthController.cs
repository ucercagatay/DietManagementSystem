using Microsoft.AspNetCore.Authorization;

namespace DietManagementSystem.API.Controllers.Public;
using DietManagementSystem.Application.Business.Commands.Auth;
using DietManagementSystem.Application.Business.Dtos.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
[Route("api/[controller]")]
public class AuthController:BaseController
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.Success)
            return Fail(result.Message);

        return Success(result, "Giriş başarılı.");
    }
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterUserCommand command)
    {
        command.Role = "User";
        var result = await _mediator.Send(command);
        if (!result.Success)
            return Fail(result.Message);

        return Success(result, "Kayıt başarılı.");
    }
   
}
