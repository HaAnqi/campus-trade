namespace CampusTrade.Application.Common;

public static class UserPresence
{
    public static readonly TimeSpan OnlineWindow = TimeSpan.FromMinutes(5);

    public static bool IsOnline(DateTime? lastActiveAt) =>
        lastActiveAt.HasValue && DateTime.UtcNow - lastActiveAt.Value <= OnlineWindow;
}
