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

        await db.Database.EnsureCreatedAsync(ct);

        if (!await db.Categories.AnyAsync(ct))
        {
            db.Categories.AddRange(
                new Category { Name = "教材图书", Description = "教材、教辅、考公考研资料", SortOrder = 1 },
                new Category { Name = "二手书籍", Description = "小说、文学、社科、经管类书籍", SortOrder = 2 },
                new Category { Name = "数码电子", Description = "手机、电脑、平板、耳机、充电器", SortOrder = 3 },
                new Category { Name = "衣物鞋帽", Description = "衣服、鞋子、帽子、包", SortOrder = 4 },
                new Category { Name = "化妆品", Description = "护肤品、彩妆、香水、工具", SortOrder = 5 },
                new Category { Name = "生活用品", Description = "收纳、清洁、小家电、日用品", SortOrder = 6 },
                new Category { Name = "运动户外", Description = "球类、健身、骑行、露营", SortOrder = 7 },
                new Category { Name = "家具家居", Description = "桌椅、收纳架、窗帘、地毯", SortOrder = 8 },
                new Category { Name = "票券卡类", Description = "优惠券、会员卡、购物券", SortOrder = 9 },
                new Category { Name = "其他杂物", Description = "其他二手物品", SortOrder = 10 });
            await db.SaveChangesAsync(ct);
            logger.LogInformation("已写入默认分类（10类）");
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