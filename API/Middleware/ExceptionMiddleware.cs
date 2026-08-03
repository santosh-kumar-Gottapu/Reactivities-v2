
using System.Text.Json;
using Application.Core;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
namespace API.Middleware;

public class ExceptionMiddleware(ILogger<ExceptionMiddleware> logger, IHostEnvironment env) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidationException(context, ex);
        }
        catch (Exception ex)
        {
            // Console.WriteLine(ex);
            // context.Response.StatusCode = 500;
            // await context.Response.WriteAsJsonAsync(new { error = ex.Message });
            await HandleException(context, ex);

        }
    }

private async Task HandleException (HttpContext context, Exception ex)
    {
        logger.LogError(ex, ex.Message);
        context.Response.ContentType= "application/json";
        context.Response.StatusCode = 500;
        var response = env.IsDevelopment() ? new AppException (context.Response.StatusCode, ex.Message, ex.StackTrace) : new AppException(context.Response.StatusCode, ex.Message, null);
        var options = new JsonSerializerOptions{PropertyNamingPolicy = JsonNamingPolicy.CamelCase};
        var json = JsonSerializer.Serialize(response, options);
        await context.Response.WriteAsync(json);
    }
    private static async Task HandleValidationException(HttpContext context, ValidationException ex)
    {
        var validationErrors = new Dictionary<string, string[]>();

        foreach (var error in ex.Errors)
        {
            if (validationErrors.TryGetValue(error.PropertyName, out var existingErrors))
            {
                validationErrors[error.PropertyName] = [..existingErrors, error.ErrorMessage];
            }
            else
            {
                validationErrors[error.PropertyName] = [error.ErrorMessage];
            }
        }

        context.Response.StatusCode = 400;
        var validationProblemDetails = new ValidationProblemDetails(validationErrors)
        {
            Status = 400,
            Title = "One or more validation errors occurred.",
            Detail = "See the errors property for details.",
            Instance = context.Request.Path
        };
        await context.Response.WriteAsJsonAsync(validationProblemDetails);
    }
}
