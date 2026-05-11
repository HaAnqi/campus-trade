using CampusTrade.Domain.Entities;

namespace CampusTrade.Infrastructure.Catalog;

public static class HotScore
{
    public static double Compute(Product p)
    {
        var days = (DateTime.UtcNow - p.CreatedAt).TotalDays;
        if (days < 0)
            days = 0;
        return p.Views * 0.3 + p.FavoritesCount * 2.0 + 1.0 / (1 + Math.Log(days + 1));
    }
}
