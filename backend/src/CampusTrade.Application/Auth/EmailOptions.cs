namespace CampusTrade.Application.Auth;

public class EmailOptions
{
    public const string SectionName = "Email";

    public bool Enabled { get; set; } = true;
    public string SmtpHost { get; set; } = "smtp.qq.com";
    public int SmtpPort { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string FromAddress { get; set; } = "1571902933@qq.com";
    public string FromName { get; set; } = "校园二手交易平台";
    public string Password { get; set; } = string.Empty;
}
