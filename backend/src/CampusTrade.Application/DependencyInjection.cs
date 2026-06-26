using CampusTrade.Application.AI;
using CampusTrade.Application.Admin;
using CampusTrade.Application.Auth;
using CampusTrade.Application.Catalog;
using CampusTrade.Application.Messages;
using CampusTrade.Application.Orders;
using CampusTrade.Application.Trade;
using CampusTrade.Application.Wanted;
using CampusTrade.Application.Support;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampusTrade.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<AiOptions>(configuration.GetSection(AiOptions.SectionName));
        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddScoped<IReviewSettingsService, ReviewSettingsService>();
        services.AddScoped<IAiReviewService, MockAiReviewService>();
        services.AddScoped<AuthService>();
        services.AddScoped<ProductService>();
        services.AddScoped<OrderService>();
        services.AddScoped<FavoriteService>();
        services.AddScoped<CommentService>();
        services.AddScoped<MessageService>();
        services.AddScoped<ReviewService>();
        services.AddScoped<WantedService>();
        services.AddScoped<SupportTicketService>();
        services.AddSingleton<SupportChatService>();
        return services;
    }
}
