using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Auth;

public static class CreditScoreRules
{
    public const decimal MinScore = 1.0m;
    public const decimal MaxScore = 5.0m;

    public static decimal Clamp(decimal score) =>
        Math.Clamp(score, MinScore, MaxScore);

    public static decimal DeltaForCompletedTrade() => 0.05m;

    public static decimal DeltaForCancelledOrder() => -0.1m;

    public static decimal DeltaForReviewRating(int rating) => rating switch
    {
        5 => 0.2m,
        4 => 0.1m,
        3 => 0m,
        2 => -0.15m,
        1 => -0.3m,
        _ => 0m,
    };

    public static void ApplyDelta(User user, decimal delta)
    {
        user.CreditScore = Clamp(user.CreditScore + delta);
        user.UpdatedAt = DateTime.UtcNow;
    }
}
