using System.Net;
using System.Text.Json;
using DietManagementSystem.Application.Business.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace DietManagementSystem.Infrastructure.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context); // pipeline devam ettir
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bir hata oluştu.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new ResponseModel<string>(
            message: "Sunucu hatası oluştu. Lütfen daha sonra tekrar deneyiniz.",
            success: false,
            errorCode: "INTERNAL_SERVER_ERROR"
        );

        var result = JsonSerializer.Serialize(response);
        return context.Response.WriteAsync(result);
    }
}