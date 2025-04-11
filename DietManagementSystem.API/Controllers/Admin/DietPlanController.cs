using DietManagementSystem.Application.Business.Commands.DietPlan;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DietManagementSystem.API.Controllers.Admin;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/[controller]")]
public class DietPlanController:BaseController
{
    private readonly IMediator _mediator;

    public DietPlanController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost("create")]
    public async Task<IActionResult> CreateDietPlan([FromBody] DietPlanCreateCommand command)
    {
        try
        {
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
    public async Task<IActionResult> GetAllDietPlans([FromQuery] DietPlanGetAllCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result,"Başarılı");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}