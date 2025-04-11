using DietManagementSystem.Application.Business.Commands.DietPlan;
using DietManagementSystem.Application.Business.Services.Client;
using DietManagementSystem.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DietManagementSystem.API.Controllers.Dietitian;

[Authorize(Roles = "Dietitian")]
[ApiController]
[Route("api/dietitian/[controller]")]
public class MealPlansController : BaseController
{
    private readonly IMediator _mediator;
    private readonly UserManager<AppUser> _userManager;

    public MealPlansController(IMediator mediator,UserManager<AppUser> userManager)
    {
        _mediator = mediator;
        _userManager = userManager;
    }
    [HttpPost("create")]
    public async Task<IActionResult> CreateDietPlan([FromBody] DietPlanDietitianCreateCommand command)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            command.User = user;
            var result = await _mediator.Send(command);
            return Success(result, "DietPlan başarıyla kaydedildi.");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> DeleteDietPlan([FromQuery] DietPlanDeleteCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result, "DietPlan başarıyla silindi.");
        }
        catch (Exception e)
        {
            return Fail(e.Message);

        }
    }
    [HttpGet("get-by-id")]
    public async Task<IActionResult> DietPlanGetById([FromQuery] DietPlanGetByIdCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result, "DietPlan başarılı.");
        }
        catch (Exception e)
        {
            return Fail(e.Message);

        }
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateDietPlan([FromBody] DietPlanUpdateCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result, "DietPlan başarıyla güncellendi.");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetAllDietPlans([FromQuery] DietPlanDietitianGetAllCommand command)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            command.UserId = user.Id;
            var result = await _mediator.Send(command);
            return Success(result,"Başarılı");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}