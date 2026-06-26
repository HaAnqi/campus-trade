using CampusTrade.Application.Abstractions;
using CampusTrade.Infrastructure.Data;
using CampusTrade.Infrastructure.Repositories;
using CampusTrade.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampusTrade.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("缺少连接字符串 ConnectionStrings:DefaultConnection");
        services.AddDbContext<AppDbContext>(options =>
            options
                .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
                .UseSqlServer(
                    cs,
                    sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name!)));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IAdminStatsRepository, AdminStatsRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<INoticeRepository, NoticeRepository>();
        services.AddScoped<IBannerRepository, BannerRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<IWantedRepository, WantedRepository>();
        services.AddScoped<ISupportTicketRepository, SupportTicketRepository>();
        services.AddScoped<IAppSettingsRepository, AppSettingsRepository>();
        
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
        services.AddScoped<IStorageService, LocalStorageService>();
        services.AddScoped<IEmailService, Email.SmtpEmailService>();
        
        return services;
    }
}
