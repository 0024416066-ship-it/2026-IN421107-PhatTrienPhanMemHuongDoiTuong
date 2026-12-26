using EduHub.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Middleware;

// Xử lý lỗi toàn cục: mọi exception chưa bắt đều đi qua đây và trở thành ProblemDetails (RFC 9457).
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        int status = ex switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            BusinessRuleException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
        else
            logger.LogWarning("Business error ({Status}): {Message}", status, ex.Message);

        var detail = (status == StatusCodes.Status500InternalServerError && !env.IsDevelopment())
            ? "Đã xảy ra lỗi hệ thống."
            : ex.Message;

        var pd = new ProblemDetails
        {
            Status = status,
            Title = ex switch
            {
                NotFoundException => "Not Found",
                ConflictException => "Conflict",
                BusinessRuleException => "Bad Request",
                _ => "Internal Server Error"
            },
            Detail = detail,
            Instance = ctx.Request.Path
        };
        pd.Extensions["traceId"] = System.Diagnostics.Activity.Current?.Id ?? ctx.TraceIdentifier;

        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(pd, options: null, contentType: "application/problem+json", ct);
        return true;
    }
}
