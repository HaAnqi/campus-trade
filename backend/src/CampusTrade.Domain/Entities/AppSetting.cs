namespace CampusTrade.Domain.Entities;

public class AppSetting
{
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
}

public static class AppSettingKeys
{
    public const string ProductAutoApprove = "ProductAutoApprove";
}
