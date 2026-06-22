using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CampusTrade.Infrastructure.Data;

public static class DataSeeder
{
    private static readonly (string Name, string Description, int SortOrder)[] DefaultCategories =
    [
        ("教材图书", "教材、教辅、考公考研资料", 1),
        ("二手书籍", "小说、文学、社科、经管类书籍", 2),
        ("数码电子", "手机、电脑、平板、耳机、充电器", 3),
        ("衣物鞋帽", "衣服、鞋子、帽子、包", 4),
        ("化妆品", "护肤品、彩妆、香水、工具", 5),
        ("生活用品", "收纳、清洁、小家电、日用品", 6),
        ("运动户外", "球类、健身、骑行、露营", 7),
        ("家具家居", "桌椅、收纳架、窗帘、地毯", 8),
        ("票券卡类", "优惠券、会员卡、购物券", 9),
        ("美妆护肤", "面膜、口红、护肤品小样", 10),
        ("食品零食", "未开封零食、饮料、特产", 11),
        ("文具办公", "笔、本子、打印耗材", 12),
        ("其他杂物", "其他二手物品", 99),
    ];

    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");

        await db.Database.MigrateAsync(ct);

        await EnsureOrderHideColumnsAsync(db, logger, ct);
        await EnsurePasswordChangeCodeColumnsAsync(db, logger, ct);
        await EnsureOrderCompleteConfirmColumnsAsync(db, logger, ct);

        await EnsureCategoriesAsync(db, logger, ct);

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

        await db.Products
            .Where(p => p.Status == DomainConstants.ProductStatus.PendingReview)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(p => p.Status, DomainConstants.ProductStatus.OnShelf)
                    .SetProperty(p => p.UpdatedAt, DateTime.UtcNow),
                ct);
    }

    private static async Task EnsureCategoriesAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        var existing = await db.Categories.Select(c => c.Name).ToListAsync(ct);
        var added = 0;
        foreach (var (name, desc, order) in DefaultCategories)
        {
            if (existing.Contains(name))
                continue;
            db.Categories.Add(new Category
            {
                Name = name,
                Description = desc,
                SortOrder = order,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            });
            added++;
        }

        if (added > 0)
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("已补充分类 {Count} 个", added);
        }
    }

    private static async Task EnsureOrderHideColumnsAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF COL_LENGTH('Orders', 'BuyerHidden') IS NULL
                ALTER TABLE Orders ADD BuyerHidden bit NOT NULL CONSTRAINT DF_Orders_BuyerHidden DEFAULT 0;
            IF COL_LENGTH('Orders', 'SellerHidden') IS NULL
                ALTER TABLE Orders ADD SellerHidden bit NOT NULL CONSTRAINT DF_Orders_SellerHidden DEFAULT 0;
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        logger.LogInformation("已检查订单隐藏字段");
    }

    private static async Task EnsurePasswordChangeCodeColumnsAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF COL_LENGTH('Users', 'PasswordChangeCode') IS NULL
                ALTER TABLE Users ADD PasswordChangeCode nvarchar(16) NULL;
            IF COL_LENGTH('Users', 'PasswordChangeCodeExpires') IS NULL
                ALTER TABLE Users ADD PasswordChangeCodeExpires datetime2 NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        logger.LogInformation("已检查密码修改验证码字段");
    }

    private static async Task EnsureOrderCompleteConfirmColumnsAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF COL_LENGTH('Orders', 'BuyerCompleteConfirmed') IS NULL
                ALTER TABLE Orders ADD BuyerCompleteConfirmed bit NOT NULL CONSTRAINT DF_Orders_BuyerCompleteConfirmed DEFAULT 0;
            IF COL_LENGTH('Orders', 'SellerCompleteConfirmed') IS NULL
                ALTER TABLE Orders ADD SellerCompleteConfirmed bit NOT NULL CONSTRAINT DF_Orders_SellerCompleteConfirmed DEFAULT 0;
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        logger.LogInformation("已检查订单双方确认完成字段");
    }
}
