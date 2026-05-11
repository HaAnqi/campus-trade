namespace CampusTrade.Application.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "CampusTrade";
    public string Audience { get; set; } = "CampusTradeClients";
    public string Key { get; set; } = string.Empty;
    public int ExpireMinutes { get; set; } = 43200;
}
