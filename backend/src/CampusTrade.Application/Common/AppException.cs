namespace CampusTrade.Application.Common;

/// <summary>业务/可预期错误，由中间件映射为 HTTP 状态与统一 JSON。</summary>
public class AppException : Exception
{
    public int StatusCode { get; }

    public AppException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }
}
