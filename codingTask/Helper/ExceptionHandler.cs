using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace codingTask.Helper;

public class ExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var error =  new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Server error",
            Detail = "An unexpected error occured"
        };

        httpContext.Response.StatusCode= error.Status.Value;
        await httpContext.Response.WriteAsJsonAsync(error, cancellationToken);
        return true;
    }
}
