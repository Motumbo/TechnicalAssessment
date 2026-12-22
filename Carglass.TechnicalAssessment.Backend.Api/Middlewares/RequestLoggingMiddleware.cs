using System.Diagnostics;

namespace Carglass.TechnicalAssessment.Backend.Api.Middlewares;

/// <summary>
/// Registra cada petición con su código de respuesta y su duración.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the RequestLoggingMiddleware class.
    /// </summary>
    /// <param name="next">The next request delegate in the pipeline.</param>
    /// <param name="logger">The logger used to record request information.</param>
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Processes an HTTP request and logs the request method, path, response status code, and elapsed time.
    /// </summary>
    /// <remarks>The elapsed time and HTTP response status are logged after request processing completes or
    /// throws.</remarks>
    /// <param name="context">The HTTP context for the current request.</param>
    /// <returns>A task that represents the asynchronous request-processing operation.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation("{Method} {Path} respondió {StatusCode} en {ElapsedMs} ms",
                context.Request.Method, context.Request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}
