namespace CampusTrade.Application.Admin;

public interface IReviewSettingsService
{
    bool AutoApprove { get; }
    ReviewSettingsDto Get();
    void SetAutoApprove(bool value);
}

public class ReviewSettingsService : IReviewSettingsService
{
    // 开发演示默认自动上架，避免「发布了别人看不到」；可在管理端关闭
    private bool _autoApprove = true;

    public bool AutoApprove => _autoApprove;

    public ReviewSettingsDto Get() => new() { AutoApprove = _autoApprove };

    public void SetAutoApprove(bool value) => _autoApprove = value;
}

public class ReviewSettingsDto
{
    public bool AutoApprove { get; set; }
}
