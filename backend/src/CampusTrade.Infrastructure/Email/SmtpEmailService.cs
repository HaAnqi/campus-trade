using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Auth;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace CampusTrade.Infrastructure.Email;

public class SmtpEmailService(IOptions<EmailOptions> options, ILogger<SmtpEmailService> logger) : IEmailService
{
    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        var cfg = options.Value;
        if (!cfg.Enabled)
        {
            logger.LogWarning("邮件未启用，跳过发送至 {To}，主题：{Subject}", to, subject);
            return;
        }

        if (string.IsNullOrWhiteSpace(cfg.FromAddress) || string.IsNullOrWhiteSpace(cfg.Password))
        {
            throw new InvalidOperationException("邮件服务未配置 SMTP 授权码，请在 appsettings.Development.json 中设置 Email:Password");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(cfg.FromName, cfg.FromAddress));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        var socketOptions = cfg.SmtpPort == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        using var client = new SmtpClient();
        await client.ConnectAsync(cfg.SmtpHost, cfg.SmtpPort, socketOptions, ct);
        await client.AuthenticateAsync(cfg.FromAddress, cfg.Password, ct);
        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);

        logger.LogInformation("邮件已发送至 {To}，主题：{Subject}", to, subject);
    }
}
