using System.Diagnostics;
using MediatR;

namespace SpeechApp.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        var requestName = typeof(TRequest).Name;
        var timer = Stopwatch.StartNew();

        logger.LogInformation("--- [START] Handling {RequestName}", requestName);

        try
        {
            var response = await next();
            timer.Stop();

            logger.LogInformation(
                "--- [END] Handled {RequestName} in {ElapsedMilliseconds}ms",
                requestName,
                timer.ElapsedMilliseconds
            );

            return response;
        }
        catch (Exception ex)
        {
            timer.Stop();
            logger.LogError(
                ex,
                "--- [ERROR] {RequestName} failed after {ElapsedMilliseconds}ms",
                requestName,
                timer.ElapsedMilliseconds
            );
            throw;
        }
    }
}
