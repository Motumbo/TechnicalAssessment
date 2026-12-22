namespace Carglass.TechnicalAssessment.Backend.Api.Middlewares;

/// <summary>
/// Provides extension methods for adding application middleware to the request pipeline.
/// </summary>
public static class MiddlewareExtensions
{
    /// <summary>
    /// Adds exception-handling middleware to the application request pipeline.
    /// </summary>
    /// <param name="app">The application builder used to configure the request pipeline.</param>
    /// <returns>The application builder for chaining additional middleware.</returns>
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
    => app.UseMiddleware<ExceptionHandlingMiddleware>();
}
