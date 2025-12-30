using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SpeechApp.Handlers;

public class GlobalExceptionHandler : IExceptionHandler
{
  private readonly ILogger<GlobalExceptionHandler> _logger;

  public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
  {
    _logger = logger;
  }

  public async ValueTask<bool> TryHandleAsync(
      HttpContext httpContext,
      Exception exception,
      CancellationToken cancellationToken)
  {
    _logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

    var (statusCode, title) = exception switch
    {
      InvalidOperationException => (StatusCodes.Status409Conflict, "Conflict"),
      UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
      KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
      _ => (StatusCodes.Status500InternalServerError, "Server Error")
    };

    var problemDetails = new ProblemDetails
    {
      Status = statusCode,
      Title = title,
      Detail = httpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment()
          ? exception.Message
          : "An unexpected error occurred.",
      Instance = httpContext.Request.Path
    };

    httpContext.Response.StatusCode = statusCode;

    await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

    return true;
  }
}
