using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Admin;

public interface IReviewSettingsService
{
    Task<bool> GetAutoApproveAsync(CancellationToken ct = default);
    Task<ReviewSettingsDto> GetAsync(CancellationToken ct = default);
    Task SetAutoApproveAsync(bool value, CancellationToken ct = default);
}

public class ReviewSettingsService(IAppSettingsRepository settings) : IReviewSettingsService
{
    public Task<bool> GetAutoApproveAsync(CancellationToken ct = default) =>
        LoadValueAsync(ct);

    public async Task<ReviewSettingsDto> GetAsync(CancellationToken ct = default) =>
        new() { AutoApprove = await LoadValueAsync(ct) };

    public Task SetAutoApproveAsync(bool value, CancellationToken ct = default) =>
        settings.SetAsync(AppSettingKeys.ProductAutoApprove, value ? "true" : "false", ct);

    private async Task<bool> LoadValueAsync(CancellationToken ct)
    {
        var raw = await settings.GetAsync(AppSettingKeys.ProductAutoApprove, ct);
        return raw == "true";
    }
}

public class ReviewSettingsDto
{
    public bool AutoApprove { get; set; }
}
