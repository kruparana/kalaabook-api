using System.Net;
using System.Text.Json;
using FluentValidation;
using KalaaBook.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KalaaBook.Api.Middleware;

public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    IHostEnvironment environment)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;

        ProblemDetails problem = exception switch
        {
            AppException appEx => new ProblemDetails
            {
                Status = appEx.StatusCode,
                Title = appEx.Title,
                Detail = appEx.Message,
                Instance = context.Request.Path
            },
            ValidationException valEx => new ValidationProblemDetails(
                valEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = (int)HttpStatusCode.BadRequest,
                Title = "Validation Failed",
                Detail = "One or more validation errors occurred.",
                Instance = context.Request.Path
            },
            DbUpdateConcurrencyException => new ProblemDetails
            {
                Status = (int)HttpStatusCode.Conflict,
                Title = "Concurrency Conflict",
                Detail = "The record was modified by another request. Please retry.",
                Instance = context.Request.Path
            },
            _ => new ProblemDetails
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Title = "Internal Server Error",
                Detail = environment.IsDevelopment()
                    ? exception.Message
                    : "An unexpected error occurred.",
                Instance = context.Request.Path
            }
        };

        problem.Extensions["traceId"] = traceId;

        if (problem.Status >= 500)
        {
            logger.LogError(exception, "Unhandled exception (TraceId: {TraceId})", traceId);
        }
        else
        {
            logger.LogWarning("Handled exception {Status}: {Message} (TraceId: {TraceId})",
                problem.Status, exception.Message, traceId);
        }

        context.Response.StatusCode = problem.Status ?? 500;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
    }
}
