using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CampusTrade.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");

        await db.Database.MigrateAsync(ct);

        if (!await db.Categories.AnyAsync(ct))
        {
            db.Categories.AddRange(
                new Category { Name = "教材图书", Description = "教材、教辅", SortOrder = 1 },
                new Category { Name = "数码电子", Description = "手机、电脑、配件", SortOrder = 2 },
                new Category { Name = "生活用品", Description = "日用品", SortOrder = 3 },
                new Category { Name = "运动户外", Description = "运动器材", SortOrder = 4 });
            await db.SaveChangesAsync(ct);
            logger.LogInformation("已写入默认分类");
        }

        if (!await db.Users.AnyAsync(u => u.Role == DomainConstants.Roles.Admin, ct))
        {
            var admin = new User
            {
                Username = "admin",
                StudentId = "0000000001",
                Email = "admin@campus.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = DomainConstants.Roles.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
            db.Users.Add(admin);
            await db.SaveChangesAsync(ct);
            logger.LogInformation("已创建管理员 admin / Admin123!（请在生产环境立即修改密码）");
        }
    }
}
