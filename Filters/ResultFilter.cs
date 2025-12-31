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
            if (r.IsSuccess)
                return Results.Ok(r.GetValue());

            return Results.Problem(
                detail: r.Error,
                statusCode: r.StatusCode,
                title: GetTitleForStatus(r.StatusCode),
                instance: context.HttpContext.Request.Path
            );
        }

        return result;
    }

    private static string GetTitleForStatus(int statusCode) =>
        statusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            404 => "Not Found",
            409 => "Conflict",
            _ => "Server Error",
        };
}
