using SpeechApp.Models.Common;

namespace SpeechApp.Filters;

public class ResultFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var result = await next(context);

        if (result is IServiceResult r)
        {
            return r.IsSuccess
                ? Results.Json(r.GetValue(), statusCode: r.StatusCode)
                : Results.Json(new { error = r.Error }, statusCode: r.StatusCode);
        }

        return result;
    }
}
