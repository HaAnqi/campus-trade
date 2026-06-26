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
        await EnsureProductCampusColumnAsync(db, logger, ct);
        await EnsureProductPreferredTradeLocationColumnAsync(db, logger, ct);
        await EnsureOrderContactColumnsAsync(db, logger, ct);
        await MigrateCreditScoreToHundredAsync(db, logger, ct);
        await EnsureWantedTablesAsync(db, logger, ct);
        await EnsureWantedPostExtraColumnsAsync(db, logger, ct);
        await EnsureWantedQuoteExtraColumnsAsync(db, logger, ct);
        await EnsureSupportTicketsTableAsync(db, logger, ct);
        await EnsureAppSettingsTableAsync(db, logger, ct);
        await EnsureUserLastActiveColumnAsync(db, logger, ct);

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
    }

    private static async Task EnsureAppSettingsTableAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string dropBrokenSql = """
            IF OBJECT_ID('AppSettings', 'U') IS NOT NULL AND COL_LENGTH('AppSettings', 'SettingKey') IS NULL
                DROP TABLE AppSettings;
            """;
        await db.Database.ExecuteSqlRawAsync(dropBrokenSql, ct);

        const string createSql = """
            IF OBJECT_ID('AppSettings', 'U') IS NULL
            BEGIN
                CREATE TABLE AppSettings (
                    SettingKey nvarchar(64) NOT NULL PRIMARY KEY,
                    SettingValue nvarchar(256) NOT NULL
                );
                INSERT INTO AppSettings (SettingKey, SettingValue) VALUES ('ProductAutoApprove', 'false');
            END
            """;
        await db.Database.ExecuteSqlRawAsync(createSql, ct);

        const string seedSql = """
            IF NOT EXISTS (SELECT 1 FROM AppSettings WHERE SettingKey = 'ProductAutoApprove')
                INSERT INTO AppSettings (SettingKey, SettingValue) VALUES ('ProductAutoApprove', 'false');
            """;
        await db.Database.ExecuteSqlRawAsync(seedSql, ct);
        logger.LogInformation("已检查系统设置表");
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

    private static async Task EnsureProductCampusColumnAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF COL_LENGTH('Products', 'Campus') IS NULL
                ALTER TABLE Products ADD Campus nvarchar(64) NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        logger.LogInformation("已检查商品校区字段");
    }

    private static async Task EnsureProductPreferredTradeLocationColumnAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF COL_LENGTH('Products', 'PreferredTradeLocation') IS NULL
                ALTER TABLE Products ADD PreferredTradeLocation nvarchar(128) NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        logger.LogInformation("已检查商品倾向交易地点字段");
    }

    private static async Task EnsureOrderContactColumnsAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF COL_LENGTH('Orders', 'ContactQq') IS NULL
                ALTER TABLE Orders ADD ContactQq nvarchar(64) NULL;
            IF COL_LENGTH('Orders', 'ContactWeChat') IS NULL
                ALTER TABLE Orders ADD ContactWeChat nvarchar(64) NULL;
            IF COL_LENGTH('Orders', 'ContactPhone') IS NULL
                ALTER TABLE Orders ADD ContactPhone nvarchar(32) NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        logger.LogInformation("已检查订单联系方式字段");
    }

    private static async Task MigrateCreditScoreToHundredAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF COL_LENGTH('Users', 'CreditScore') IS NOT NULL
            BEGIN
                DECLARE @prec int, @scale int;
                SELECT @prec = NUMERIC_PRECISION, @scale = NUMERIC_SCALE
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'CreditScore';
                IF @prec < 5
                    ALTER TABLE Users ALTER COLUMN CreditScore decimal(5,2) NOT NULL;
            END

            UPDATE Users SET CreditScore = CASE WHEN CreditScore * 20 > 100 THEN 100 ELSE CreditScore * 20 END
            WHERE CreditScore > 0 AND CreditScore <= 5.01;
            """;
        var affected = await db.Database.ExecuteSqlRawAsync(sql, ct);
        if (affected > 0)
            logger.LogInformation("已将 {Count} 个用户信用分迁移为百分制", affected);
    }

    private static async Task EnsureWantedTablesAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF OBJECT_ID('WantedPosts', 'U') IS NULL
            BEGIN
                CREATE TABLE WantedPosts (
                    WantedPostId int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    UserId int NOT NULL,
                    CategoryId int NULL,
                    Title nvarchar(200) NOT NULL,
                    Description nvarchar(max) NOT NULL,
                    Campus nvarchar(64) NOT NULL,
                    Budget decimal(10,2) NULL,
                    Status nvarchar(32) NOT NULL,
                    CreatedAt datetime2 NOT NULL,
                    UpdatedAt datetime2 NOT NULL,
                    CONSTRAINT FK_WantedPosts_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
                );
            END
            IF OBJECT_ID('WantedQuotes', 'U') IS NULL
            BEGIN
                CREATE TABLE WantedQuotes (
                    QuoteId int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    WantedPostId int NOT NULL,
                    SellerId int NOT NULL,
                    ProductId int NOT NULL,
                    Price decimal(10,2) NOT NULL,
                    Message nvarchar(500) NULL,
                    Status nvarchar(32) NOT NULL,
                    OrderId int NULL,
                    CreatedAt datetime2 NOT NULL,
                    CONSTRAINT FK_WantedQuotes_Posts FOREIGN KEY (WantedPostId) REFERENCES WantedPosts(WantedPostId) ON DELETE CASCADE,
                    CONSTRAINT FK_WantedQuotes_Sellers FOREIGN KEY (SellerId) REFERENCES Users(UserId),
                    CONSTRAINT FK_WantedQuotes_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
                    CONSTRAINT FK_WantedQuotes_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId)
                );
            END
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        logger.LogInformation("已检查求购模块数据表");
    }

    private static async Task EnsureWantedPostExtraColumnsAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string alterSql = """
            IF COL_LENGTH('WantedPosts', 'BudgetMin') IS NULL
                ALTER TABLE WantedPosts ADD BudgetMin decimal(10,2) NULL;
            IF COL_LENGTH('WantedPosts', 'BudgetMax') IS NULL
                ALTER TABLE WantedPosts ADD BudgetMax decimal(10,2) NULL;
            IF COL_LENGTH('WantedPosts', 'ImageUrl') IS NULL
                ALTER TABLE WantedPosts ADD ImageUrl nvarchar(512) NULL;
            IF COL_LENGTH('WantedPosts', 'PreferredTradeLocation') IS NULL
                ALTER TABLE WantedPosts ADD PreferredTradeLocation nvarchar(128) NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(alterSql, ct);

        const string migrateBudgetSql = """
            IF COL_LENGTH('WantedPosts', 'BudgetMax') IS NOT NULL AND COL_LENGTH('WantedPosts', 'Budget') IS NOT NULL
                UPDATE WantedPosts SET BudgetMax = Budget WHERE Budget IS NOT NULL AND BudgetMax IS NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(migrateBudgetSql, ct);
        logger.LogInformation("已检查求购扩展字段");
    }

    private static async Task EnsureWantedQuoteExtraColumnsAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string alterSql = """
            IF COL_LENGTH('WantedQuotes', 'PreferredTradeLocation') IS NULL
                ALTER TABLE WantedQuotes ADD PreferredTradeLocation nvarchar(128) NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(alterSql, ct);

        const string nullableProductSql = """
            IF OBJECT_ID('WantedQuotes', 'U') IS NOT NULL
               AND COL_LENGTH('WantedQuotes', 'ProductId') IS NOT NULL
               AND (SELECT is_nullable FROM sys.columns WHERE object_id = OBJECT_ID('WantedQuotes') AND name = 'ProductId') = 0
            BEGIN
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_WantedQuotes_Products')
                    ALTER TABLE WantedQuotes DROP CONSTRAINT FK_WantedQuotes_Products;
                ALTER TABLE WantedQuotes ALTER COLUMN ProductId int NULL;
                ALTER TABLE WantedQuotes ADD CONSTRAINT FK_WantedQuotes_Products
                    FOREIGN KEY (ProductId) REFERENCES Products(ProductId);
            END
            """;
        await db.Database.ExecuteSqlRawAsync(nullableProductSql, ct);
        logger.LogInformation("已检查应标扩展字段");
    }

    private static async Task EnsureUserLastActiveColumnAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF COL_LENGTH('Users', 'LastActiveAt') IS NULL
                ALTER TABLE Users ADD LastActiveAt datetime2 NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        logger.LogInformation("已检查用户在线活跃字段");
    }

    private static async Task EnsureSupportTicketsTableAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        const string sql = """
            IF OBJECT_ID('SupportTickets', 'U') IS NULL
            BEGIN
                CREATE TABLE SupportTickets (
                    TicketId int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    UserId int NOT NULL,
                    Category nvarchar(32) NOT NULL,
                    OrderId int NULL,
                    Title nvarchar(200) NOT NULL,
                    Content nvarchar(max) NOT NULL,
                    Status nvarchar(32) NOT NULL,
                    AdminReply nvarchar(max) NULL,
                    CreatedAt datetime2 NOT NULL,
                    UpdatedAt datetime2 NOT NULL,
                    CONSTRAINT FK_SupportTickets_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
                    CONSTRAINT FK_SupportTickets_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId)
                );
            END
            """;
        await db.Database.ExecuteSqlRawAsync(sql, ct);

        const string imageSql = """
            IF COL_LENGTH('SupportTickets', 'ImageUrls') IS NULL
                ALTER TABLE SupportTickets ADD ImageUrls nvarchar(max) NULL;
            """;
        await db.Database.ExecuteSqlRawAsync(imageSql, ct);
        logger.LogInformation("已检查反馈申诉工单表");
    }
}
