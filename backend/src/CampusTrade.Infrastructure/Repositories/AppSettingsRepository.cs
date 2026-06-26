using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class AppSettingsRepository(AppDbContext db) : IAppSettingsRepository
{
    public async Task<string?> GetAsync(string key, CancellationToken ct = default)
    {
        var row = await db.AppSettings.AsNoTracking()
            .FirstOrDefaultAsync(x => x.SettingKey == key, ct);
        return row?.SettingValue;
    }

    public async Task SetAsync(string key, string value, CancellationToken ct = default)
    {
        var row = await db.AppSettings.FirstOrDefaultAsync(x => x.SettingKey == key, ct);
        if (row == null)
            db.AppSettings.Add(new AppSetting { SettingKey = key, SettingValue = value });
        else
            row.SettingValue = value;
        await db.SaveChangesAsync(ct);
    }
}
