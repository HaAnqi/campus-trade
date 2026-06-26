using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Auth;

/// <summary>百分制信用分：初始 100，范围 0～100。</summary>
public static class CreditScoreRules
{
    public const decimal MinScore = 0m;
    public const decimal MaxScore = 100m;
    public const decimal InitialScore = 100m;

    public static decimal Clamp(decimal score) =>
        Math.Clamp(score, MinScore, MaxScore);

    public static decimal DeltaForCompletedTrade() => 1m;

    public static decimal DeltaForCancelledOrder() => -2m;

    public static decimal DeltaForReviewRating(int rating) => rating switch
    {
        5 => 4m,
        4 => 2m,
        3 => 0m,
        2 => -3m,
        1 => -6m,
        _ => 0m,
    };

    public static void ApplyDelta(User user, decimal delta)
    {
        user.CreditScore = Clamp(user.CreditScore + delta);
        user.UpdatedAt = DateTime.UtcNow;
    }
}
