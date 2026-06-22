-- Repair out-of-sync CampusTradeDb without dropping data
IF OBJECT_ID(N'Banners', N'U') IS NULL
BEGIN
    CREATE TABLE [Banners] (
        [BannerId] int NOT NULL IDENTITY,
        [ImageUrl] nvarchar(max) NOT NULL,
        [LinkUrl] nvarchar(max) NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Banners] PRIMARY KEY ([BannerId])
    );
END;

IF OBJECT_ID(N'Notices', N'U') IS NULL
BEGIN
    CREATE TABLE [Notices] (
        [NoticeId] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [Content] nvarchar(max) NOT NULL,
        [PublishedBy] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [PublisherUserId] int NOT NULL,
        CONSTRAINT [PK_Notices] PRIMARY KEY ([NoticeId]),
        CONSTRAINT [FK_Notices_Users_PublisherUserId] FOREIGN KEY ([PublisherUserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Notices_PublisherUserId] ON [Notices] ([PublisherUserId]);
END;

IF OBJECT_ID(N'Addresses', N'U') IS NULL
BEGIN
    CREATE TABLE [Addresses] (
        [AddressId] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ReceiverName] nvarchar(max) NOT NULL,
        [Phone] nvarchar(max) NOT NULL,
        [Province] nvarchar(max) NOT NULL,
        [City] nvarchar(max) NOT NULL,
        [District] nvarchar(max) NOT NULL,
        [Detail] nvarchar(max) NOT NULL,
        [IsDefault] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Addresses] PRIMARY KEY ([AddressId]),
        CONSTRAINT [FK_Addresses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Addresses_UserId] ON [Addresses] ([UserId]);
END;

IF OBJECT_ID(N'Reviews', N'U') IS NULL
BEGIN
    CREATE TABLE [Reviews] (
        [ReviewId] int NOT NULL IDENTITY,
        [OrderId] int NOT NULL,
        [ReviewerId] int NOT NULL,
        [RevieweeId] int NOT NULL,
        [Rating] int NOT NULL,
        [Content] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Reviews] PRIMARY KEY ([ReviewId]),
        CONSTRAINT [FK_Reviews_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([OrderId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Reviews_Users_RevieweeId] FOREIGN KEY ([RevieweeId]) REFERENCES [Users] ([UserId]),
        CONSTRAINT [FK_Reviews_Users_ReviewerId] FOREIGN KEY ([ReviewerId]) REFERENCES [Users] ([UserId])
    );
    CREATE UNIQUE INDEX [IX_Reviews_OrderId_ReviewerId] ON [Reviews] ([OrderId], [ReviewerId]);
    CREATE INDEX [IX_Reviews_RevieweeId] ON [Reviews] ([RevieweeId]);
    CREATE INDEX [IX_Reviews_ReviewerId] ON [Reviews] ([ReviewerId]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Messages_ReceiverId' AND object_id = OBJECT_ID('Messages'))
    CREATE INDEX [IX_Messages_ReceiverId] ON [Messages] ([ReceiverId]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Messages_SenderId' AND object_id = OBJECT_ID('Messages'))
    CREATE INDEX [IX_Messages_SenderId] ON [Messages] ([SenderId]);

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260511142645_AddFavoritesCommentsNoticesBanners')
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260511142645_AddFavoritesCommentsNoticesBanners', N'10.0.0');

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260622083740_AddMessagesAddressesReviews')
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260622083740_AddMessagesAddressesReviews', N'10.0.0');
