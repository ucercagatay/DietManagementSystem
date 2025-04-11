using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Services.DietPlan;
using DietManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DietManagementSystem.API.Controllers.Public;

[Authorize(Roles = "User")]
[ApiController]
[Route("api/dietitian/[controller]")]
public class DietPlanController : BaseController
{
    private readonly IMediator _mediator;
    private readonly UserManager<AppUser> _userManager;
    public DietPlanController(IMediator mediator,UserManager<AppUser> userManager)
    {
        _mediator = mediator;
        _userManager = userManager;
    }

    [HttpGet("user-plan")]
    public async Task<IActionResult> GetUserDietPlan(UserDietPlanGetCommand command)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            command.User = user;
            var result = await _mediator.Send(command);
            return Success(result, "Başarılı");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("user-plan-by-id")]
    public async Task<IActionResult> GetUserDietPlan(DietPlanGetByIdCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result, "Başarılı");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}