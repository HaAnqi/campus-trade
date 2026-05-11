using System.Net;
using System.Text.Json;
using CampusTrade.Application.Common;

namespace CampusTrade.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex)
        {
            logger.LogWarning(ex, "业务异常: {Message}", ex.Message);
            await WriteJson(context, ex.StatusCode, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "未处理异常");
            await WriteJson(
                context,
                (int)HttpStatusCode.InternalServerError,
                new { message = "服务器内部错误" });
        }
    }

    private static async Task WriteJson(HttpContext context, int statusCode, object body)
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(body));
    }
}
