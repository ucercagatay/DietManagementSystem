using DietManagementSystem.Application.Business.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DietManagementSystem.API.Controllers.Admin;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/[controller]")]
public class MealController:BaseController
{
    private readonly IMediator _mediator;

    public MealController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateMeal([FromBody] MealCreateCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result, "Meal başarıyla kaydedildi.");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> DeleteMeal([FromQuery] MealDeleteCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result, "Meal başarıyla silindi.");
        }
        catch (Exception e)
        {
            return Fail(e.Message);

        }
    }
    [HttpGet("get-by-id")]
    public async Task<IActionResult> MealGetById([FromQuery] MealGetByIdCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result, "Meal başarılı.");
        }
        catch (Exception e)
        {
            return Fail(e.Message);

        }
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateMeal([FromBody] MealUpdateCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Success(result, "Meal başarıyla güncellendi.");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetAllMeals([FromQuery] MealGetAllCommand command)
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