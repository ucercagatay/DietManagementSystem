using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DietManagementSystem.Application.Business.Common;

namespace DietManagementSystem.API.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected Guid UserId => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
        protected string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        protected IActionResult Success<T>(T data, string message = "") =>
            Ok(new ResponseModel<T>(data, message, true));

        protected IActionResult Fail(string message, string? errorCode = null) =>
            BadRequest(new ResponseModel<string>(message, false, errorCode));

        protected IActionResult NotFoundResponse(string message, string? errorCode = null) =>
            NotFound(new ResponseModel<string>(message, false, errorCode));

        protected IActionResult UnauthorizedResponse(string message = "Yetkisiz erişim.", string? errorCode = null) =>
            Unauthorized(new ResponseModel<string>(message, false, errorCode));

    }
}