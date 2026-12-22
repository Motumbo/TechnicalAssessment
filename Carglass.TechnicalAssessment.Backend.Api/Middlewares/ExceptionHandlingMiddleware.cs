using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Middlewares;

/// <summary>
/// Traduce las excepciones a respuestas ProblemDetails (RFC 7807) con el código HTTP adecuado,
/// para que los controllers no tengan que repetir try/catch.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problem = exception switch
        {
            ValidationException validationException => BuildValidationProblem(validationException),
            EntityNotFoundException => BuildProblem(StatusCodes.Status404NotFound, "Recurso no encontrado", exception.Message),
            EntityConflictException => BuildProblem(StatusCodes.Status409Conflict, "Conflicto", exception.Message),
            _ => BuildProblem(StatusCodes.Status500InternalServerError, "Error interno", "Se ha producido un error inesperado.")
        };

        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Error no controlado procesando {Method} {Path}", context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning("Petición {Method} {Path} rechazada ({StatusCode}): {Message}",
                context.Request.Method, context.Request.Path, problem.Status, exception.Message);
        }

        problem.Instance = context.Request.Path;
        problem.Extensions["traceId"] = context.TraceIdentifier;

        context.Response.StatusCode = problem.Status!.Value;
        context.Response.ContentType = "application/problem+json";
        return context.Response.WriteAsJsonAsync<object>(problem, options: null, contentType: "application/problem+json");
    }

    private static ProblemDetails BuildProblem(int status, string title, string detail)
        => new() { Status = status, Title = title, Detail = detail };

    private static ValidationProblemDetails BuildValidationProblem(ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Error de validación",
            Detail = exception.Message
        };
    }
}
