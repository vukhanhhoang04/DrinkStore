/* ============================================================================
   I-HUTECH COFFEE & TEA (DrinkStoreDb) — FULL SQL SERVER SCRIPT
   - Chạy trực tiếp trong SQL Server Management Studio (SSMS)
   - Tự tạo Database [DrinkStoreDb], toàn bộ bảng, khóa ngoại, index,
     lịch sử EF Core Migrations và dữ liệu mẫu (5 danh mục, 14 đồ uống,
     3 size, 6 topping, 15 nguyên liệu, 14 công thức pha chế, 2 mã giảm giá).
   - Khi mở dự án bằng Visual Studio và chạy (F5), IdentitySeeder &
     SampleDataSeeder sẽ tự tạo sẵn 3 tài khoản mẫu (Admin/Staff/Customer).
   ============================================================================ */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'DrinkStoreDb') IS NULL
BEGIN
    CREATE DATABASE [DrinkStoreDb];
END;
GO

USE [DrinkStoreDb];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ----------------------------------------------------------------------------
   1. Bảng lịch sử Migration của EF Core
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'[dbo].[__EFMigrationsHistory]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId]    NVARCHAR(150) NOT NULL,
        [ProductVersion] NVARCHAR(32)  NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

/* ----------------------------------------------------------------------------
   2. Các bảng ASP.NET Core Identity (Tài khoản & Phân quyền)
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'[dbo].[AspNetRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetRoles] (
        [Id]               NVARCHAR(450) NOT NULL,
        [Name]             NVARCHAR(256) NULL,
        [NormalizedName]   NVARCHAR(256) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
    CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
END;
GO

IF OBJECT_ID(N'[dbo].[AspNetUsers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUsers] (
        [Id]                   NVARCHAR(450)      NOT NULL,
        [FullName]             NVARCHAR(MAX)      NOT NULL DEFAULT N'',
        [UserName]             NVARCHAR(256)      NULL,
        [NormalizedUserName]   NVARCHAR(256)      NULL,
        [Email]                NVARCHAR(256)      NULL,
        [NormalizedEmail]      NVARCHAR(256)      NULL,
        [EmailConfirmed]       BIT                NOT NULL DEFAULT 0,
        [PasswordHash]         NVARCHAR(MAX)      NULL,
        [SecurityStamp]        NVARCHAR(MAX)      NULL,
        [ConcurrencyStamp]     NVARCHAR(MAX)      NULL,
        [PhoneNumber]          NVARCHAR(MAX)      NULL,
        [PhoneNumberConfirmed] BIT                NOT NULL DEFAULT 0,
        [TwoFactorEnabled]     BIT                NOT NULL DEFAULT 0,
        [LockoutEnd]           DATETIMEOFFSET(7)  NULL,
        [LockoutEnabled]       BIT                NOT NULL DEFAULT 0,
        [AccessFailedCount]    INT                NOT NULL DEFAULT 0,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
    CREATE INDEX [EmailIndex] ON [dbo].[AspNetUsers] ([NormalizedEmail]);
    CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
END;
GO

IF OBJECT_ID(N'[dbo].[AspNetRoleClaims]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetRoleClaims] (
        [Id]         INT           IDENTITY(1,1) NOT NULL,
        [RoleId]     NVARCHAR(450) NOT NULL,
        [ClaimType]  NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [dbo].[AspNetRoleClaims] ([RoleId]);
END;
GO

IF OBJECT_ID(N'[dbo].[AspNetUserClaims]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserClaims] (
        [Id]         INT           IDENTITY(1,1) NOT NULL,
        [UserId]     NVARCHAR(450) NOT NULL,
        [ClaimType]  NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [dbo].[AspNetUserClaims] ([UserId]);
END;
GO

IF OBJECT_ID(N'[dbo].[AspNetUserLogins]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserLogins] (
        [LoginProvider]       NVARCHAR(450) NOT NULL,
        [ProviderKey]         NVARCHAR(450) NOT NULL,
        [ProviderDisplayName] NVARCHAR(MAX) NULL,
        [UserId]              NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [dbo].[AspNetUserLogins] ([UserId]);
END;
GO

IF OBJECT_ID(N'[dbo].[AspNetUserRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserRoles] (
        [UserId] NVARCHAR(450) NOT NULL,
        [RoleId] NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [dbo].[AspNetUserRoles] ([RoleId]);
END;
GO

IF OBJECT_ID(N'[dbo].[AspNetUserTokens]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserTokens] (
        [UserId]        NVARCHAR(450) NOT NULL,
        [LoginProvider] NVARCHAR(450) NOT NULL,
        [Name]          NVARCHAR(450) NOT NULL,
        [Value]         NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

/* ----------------------------------------------------------------------------
   3. Các bảng nghiệp vụ I-Hutech Coffee & Tea
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'[dbo].[Categories]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Categories] (
        [CategoryId]   INT           IDENTITY(1,1) NOT NULL,
        [Name]         NVARCHAR(100) NOT NULL,
        [Slug]         NVARCHAR(100) NOT NULL DEFAULT N'',
        [Description]  NVARCHAR(300) NOT NULL DEFAULT N'',
        [DisplayOrder] INT           NOT NULL DEFAULT 0,
        [Active]       BIT           NOT NULL DEFAULT 1,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
    );
    CREATE UNIQUE INDEX [IX_Categories_Name] ON [dbo].[Categories] ([Name]);
END;
GO

IF OBJECT_ID(N'[dbo].[DrinkSizes]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DrinkSizes] (
        [SizeId]           INT           IDENTITY(1,1) NOT NULL,
        [Code]             NVARCHAR(10)  NOT NULL,
        [Name]             NVARCHAR(50)  NOT NULL,
        [PriceAdjustment]  DECIMAL(18,2) NOT NULL DEFAULT 0,
        [RecipeMultiplier] DECIMAL(5,2)  NOT NULL DEFAULT 1.00,
        [DisplayOrder]     INT           NOT NULL DEFAULT 0,
        [Active]           BIT           NOT NULL DEFAULT 1,
        CONSTRAINT [PK_DrinkSizes] PRIMARY KEY ([SizeId])
    );
    CREATE UNIQUE INDEX [IX_DrinkSizes_Code] ON [dbo].[DrinkSizes] ([Code]);
END;
GO

IF OBJECT_ID(N'[dbo].[Toppings]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Toppings] (
        [ToppingId] INT           IDENTITY(1,1) NOT NULL,
        [Name]      NVARCHAR(100) NOT NULL,
        [Price]     DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Active]    BIT           NOT NULL DEFAULT 1,
        CONSTRAINT [PK_Toppings] PRIMARY KEY ([ToppingId])
    );
END;
GO

IF OBJECT_ID(N'[dbo].[Coupons]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Coupons] (
        [Code]          NVARCHAR(450) NOT NULL,
        [Percentage]    DECIMAL(5,2)  NOT NULL,
        [ValidFrom]     DATETIME2(7)  NOT NULL,
        [ValidTo]       DATETIME2(7)  NOT NULL,
        [MinOrderValue] DECIMAL(18,2) NOT NULL,
        CONSTRAINT [PK_Coupons] PRIMARY KEY ([Code])
    );
END;
GO

IF OBJECT_ID(N'[dbo].[Ingredients]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ingredients] (
        [IngredientId]     INT           IDENTITY(1,1) NOT NULL,
        [Name]             NVARCHAR(MAX) NOT NULL,
        [Unit]             NVARCHAR(MAX) NOT NULL,
        [OnHand]           DECIMAL(18,3) NOT NULL DEFAULT 0,
        [Reserved]         DECIMAL(18,3) NOT NULL DEFAULT 0,
        [ReorderThreshold] DECIMAL(18,3) NOT NULL DEFAULT 0,
        CONSTRAINT [PK_Ingredients] PRIMARY KEY ([IngredientId])
    );
END;
GO

IF OBJECT_ID(N'[dbo].[MenuItems]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MenuItems] (
        [ItemId]      INT           IDENTITY(1,1) NOT NULL,
        [Name]        NVARCHAR(100) NOT NULL,
        [Description] NVARCHAR(MAX) NOT NULL DEFAULT N'',
        [BasePrice]   DECIMAL(18,2) NOT NULL,
        [Active]      BIT           NOT NULL DEFAULT 1,
        [ImageUrl]    NVARCHAR(MAX) NOT NULL DEFAULT N'',
        [CategoryId]  INT           NULL,
        CONSTRAINT [PK_MenuItems] PRIMARY KEY ([ItemId]),
        CONSTRAINT [FK_MenuItems_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories] ([CategoryId]) ON DELETE SET NULL
    );
    CREATE INDEX [IX_MenuItems_CategoryId] ON [dbo].[MenuItems] ([CategoryId]);
END;
GO

IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]             INT           IDENTITY(1,1) NOT NULL,
        [Name]           NVARCHAR(100) NOT NULL,
        [Phone]          NVARCHAR(20)  NOT NULL DEFAULT N'',
        [Email]          NVARCHAR(MAX) NOT NULL,
        [UserType]       NVARCHAR(13)  NOT NULL,
        [Address]        NVARCHAR(MAX) NULL,
        [EmployeeCode]   NVARCHAR(MAX) NULL,
        [ShiftSchedule]  NVARCHAR(MAX) NULL,
        [IdentityUserId] NVARCHAR(450) NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_AspNetUsers_IdentityUserId] FOREIGN KEY ([IdentityUserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
    CREATE UNIQUE INDEX [IX_Users_IdentityUserId] ON [dbo].[Users] ([IdentityUserId]) WHERE [IdentityUserId] IS NOT NULL;
END;
GO

IF OBJECT_ID(N'[dbo].[Recipes]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Recipes] (
        [RecipeId]     INT           IDENTITY(1,1) NOT NULL,
        [MenuItemId]   INT           NOT NULL,
        [Size]         NVARCHAR(450) NOT NULL,
        [Instructions] NVARCHAR(MAX) NOT NULL DEFAULT N'',
        CONSTRAINT [PK_Recipes] PRIMARY KEY ([RecipeId]),
        CONSTRAINT [FK_Recipes_MenuItems_MenuItemId] FOREIGN KEY ([MenuItemId]) REFERENCES [dbo].[MenuItems] ([ItemId]) ON DELETE NO ACTION
    );
    CREATE UNIQUE INDEX [IX_Recipes_MenuItemId_Size] ON [dbo].[Recipes] ([MenuItemId], [Size]);
END;
GO

IF OBJECT_ID(N'[dbo].[RecipeItems]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[RecipeItems] (
        [RecipeItemId]   INT           IDENTITY(1,1) NOT NULL,
        [RecipeId]       INT           NOT NULL,
        [IngredientId]   INT           NOT NULL,
        [RequiredAmount] DECIMAL(18,3) NOT NULL,
        [Unit]           NVARCHAR(MAX) NOT NULL,
        CONSTRAINT [PK_RecipeItems] PRIMARY KEY ([RecipeItemId]),
        CONSTRAINT [FK_RecipeItems_Recipes_RecipeId] FOREIGN KEY ([RecipeId]) REFERENCES [dbo].[Recipes] ([RecipeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_RecipeItems_Ingredients_IngredientId] FOREIGN KEY ([IngredientId]) REFERENCES [dbo].[Ingredients] ([IngredientId]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_RecipeItems_IngredientId] ON [dbo].[RecipeItems] ([IngredientId]);
    CREATE UNIQUE INDEX [IX_RecipeItems_RecipeId_IngredientId] ON [dbo].[RecipeItems] ([RecipeId], [IngredientId]);
END;
GO

IF OBJECT_ID(N'[dbo].[Orders]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Orders] (
        [OrderId]       INT           IDENTITY(1,1) NOT NULL,
        [OrderDate]     DATETIME2(7)  NOT NULL,
        [Status]        INT           NOT NULL DEFAULT 0,
        [Subtotal]      DECIMAL(18,2) NOT NULL,
        [Discount]      DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Total]         DECIMAL(18,2) NOT NULL,
        [CustomerId]    INT           NOT NULL,
        [CouponCode]    NVARCHAR(450) NULL,
        [PaymentMethod] NVARCHAR(MAX) NOT NULL DEFAULT N'COD',
        [Note]          NVARCHAR(MAX) NOT NULL DEFAULT N'',
        CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
        CONSTRAINT [FK_Orders_Users_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Orders_Coupons_CouponCode] FOREIGN KEY ([CouponCode]) REFERENCES [dbo].[Coupons] ([Code]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_Orders_CustomerId] ON [dbo].[Orders] ([CustomerId]);
    CREATE INDEX [IX_Orders_CouponCode] ON [dbo].[Orders] ([CouponCode]);
END;
GO

IF OBJECT_ID(N'[dbo].[OrderItems]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[OrderItems] (
        [OrderItemId]       INT           IDENTITY(1,1) NOT NULL,
        [OrderId]           INT           NOT NULL,
        [MenuItemId]        INT           NOT NULL,
        [Quantity]          INT           NOT NULL,
        [Size]              NVARCHAR(MAX) NOT NULL DEFAULT N'M',
        [UnitPriceSnapshot] DECIMAL(18,2) NOT NULL,
        [SugarLevel]        NVARCHAR(MAX) NOT NULL DEFAULT N'100%',
        [IceLevel]          NVARCHAR(MAX) NOT NULL DEFAULT N'Đá vừa',
        [ToppingsSummary]   NVARCHAR(MAX) NOT NULL DEFAULT N'',
        [ToppingsTotal]     DECIMAL(18,2) NOT NULL DEFAULT 0,
        CONSTRAINT [PK_OrderItems] PRIMARY KEY ([OrderItemId]),
        CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([OrderId]) ON DELETE CASCADE,
        CONSTRAINT [FK_OrderItems_MenuItems_MenuItemId] FOREIGN KEY ([MenuItemId]) REFERENCES [dbo].[MenuItems] ([ItemId]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_OrderItems_OrderId] ON [dbo].[OrderItems] ([OrderId]);
    CREATE INDEX [IX_OrderItems_MenuItemId] ON [dbo].[OrderItems] ([MenuItemId]);
END;
GO

IF OBJECT_ID(N'[dbo].[Payments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Payments] (
        [PaymentId]   INT           IDENTITY(1,1) NOT NULL,
        [OrderId]     INT           NOT NULL,
        [Amount]      DECIMAL(18,2) NOT NULL,
        [Status]      INT           NOT NULL DEFAULT 0,
        [RequestKey]  NVARCHAR(MAX) NOT NULL DEFAULT N'',
        [ProviderRef] NVARCHAR(MAX) NOT NULL DEFAULT N'',
        CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
        CONSTRAINT [FK_Payments_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([OrderId]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Payments_OrderId] ON [dbo].[Payments] ([OrderId]);
END;
GO

IF OBJECT_ID(N'[dbo].[ProductReviews]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ProductReviews] (
        [ReviewId]       INT            IDENTITY(1,1) NOT NULL,
        [MenuItemId]     INT            NOT NULL,
        [IdentityUserId] NVARCHAR(450)  NOT NULL,
        [ReviewerName]   NVARCHAR(100)  NOT NULL,
        [Rating]         INT            NOT NULL,
        [Comment]        NVARCHAR(1000) NOT NULL DEFAULT N'',
        [CreatedAt]      DATETIME2(7)   NOT NULL,
        CONSTRAINT [PK_ProductReviews] PRIMARY KEY ([ReviewId]),
        CONSTRAINT [FK_ProductReviews_MenuItems_MenuItemId] FOREIGN KEY ([MenuItemId]) REFERENCES [dbo].[MenuItems] ([ItemId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ProductReviews_AspNetUsers_IdentityUserId] FOREIGN KEY ([IdentityUserId]) REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_ProductReviews_MenuItemId] ON [dbo].[ProductReviews] ([MenuItemId]);
    CREATE INDEX [IX_ProductReviews_IdentityUserId] ON [dbo].[ProductReviews] ([IdentityUserId]);
END;
GO

/* ----------------------------------------------------------------------------
   4. Ghi nhận lịch sử EF Core Migrations để không bị xung đột khi chạy app
   ---------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261023130402_v1')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261023130402_v1', N'10.0.13');
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261024075039_AddIdentityToDrinkStore')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261024075039_AddIdentityToDrinkStore', N'10.0.13');
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261028064106_LinkCustomerToIdentity')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261028064106_LinkCustomerToIdentity', N'10.0.13');
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261130080500_AddFullEcommerceFeatures')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261130080500_AddFullEcommerceFeatures', N'10.0.13');
GO

/* ----------------------------------------------------------------------------
   5. Dữ liệu mẫu: Vai trò, Danh mục, Size, Topping, Nguyên liệu, 14 Đồ uống,
      14 Công thức pha chế và 2 Mã giảm giá
   ---------------------------------------------------------------------------- */
-- 5.1 Vai trò (Roles)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = N'ADMIN')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (CONVERT(NVARCHAR(450), NEWID()), N'Admin', N'ADMIN', CONVERT(NVARCHAR(MAX), NEWID()));
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = N'SHIFTMANAGER')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (CONVERT(NVARCHAR(450), NEWID()), N'ShiftManager', N'SHIFTMANAGER', CONVERT(NVARCHAR(MAX), NEWID()));
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = N'STAFF')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (CONVERT(NVARCHAR(450), NEWID()), N'Staff', N'STAFF', CONVERT(NVARCHAR(MAX), NEWID()));
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = N'CUSTOMER')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (CONVERT(NVARCHAR(450), NEWID()), N'Customer', N'CUSTOMER', CONVERT(NVARCHAR(MAX), NEWID()));
GO

-- 5.2 Danh mục đồ uống (5 danh mục)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Categories] WHERE [Name] = N'Cà phê')
    INSERT INTO [dbo].[Categories] ([Name], [Slug], [Description], [DisplayOrder], [Active]) VALUES (N'Cà phê', N'ca-phe', N'Cà phê phin rang xay truyền thống và biến tấu đậm vị.', 1, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Categories] WHERE [Name] = N'Trà sữa')
    INSERT INTO [dbo].[Categories] ([Name], [Slug], [Description], [DisplayOrder], [Active]) VALUES (N'Trà sữa', N'tra-sua', N'Trà sữa thơm ngậy vị trà cùng nhiều topping hấp dẫn.', 2, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Categories] WHERE [Name] = N'Trà trái cây')
    INSERT INTO [dbo].[Categories] ([Name], [Slug], [Description], [DisplayOrder], [Active]) VALUES (N'Trà trái cây', N'tra-trai-cay', N'Trà ủ lạnh thanh mát kết hợp trái cây tươi tự nhiên.', 3, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Categories] WHERE [Name] = N'Nước ép')
    INSERT INTO [dbo].[Categories] ([Name], [Slug], [Description], [DisplayOrder], [Active]) VALUES (N'Nước ép', N'nuoc-ep', N'Nước ép trái cây nguyên chất giàu vitamin, ép tươi mỗi ly.', 4, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Categories] WHERE [Name] = N'Matcha & Đá xay')
    INSERT INTO [dbo].[Categories] ([Name], [Slug], [Description], [DisplayOrder], [Active]) VALUES (N'Matcha & Đá xay', N'matcha-da-xay', N'Bột matcha Nhật Bản êm dịu kết hợp sữa tươi và kem béo.', 5, 1);
GO

-- 5.3 Kích cỡ (Sizes)
IF NOT EXISTS (SELECT 1 FROM [dbo].[DrinkSizes] WHERE [Code] = N'S')
    INSERT INTO [dbo].[DrinkSizes] ([Code], [Name], [PriceAdjustment], [RecipeMultiplier], [DisplayOrder], [Active]) VALUES (N'S', N'Size S (Nhỏ)', -5000.00, 0.80, 1, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[DrinkSizes] WHERE [Code] = N'M')
    INSERT INTO [dbo].[DrinkSizes] ([Code], [Name], [PriceAdjustment], [RecipeMultiplier], [DisplayOrder], [Active]) VALUES (N'M', N'Size M (Vừa)', 0.00, 1.00, 2, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[DrinkSizes] WHERE [Code] = N'L')
    INSERT INTO [dbo].[DrinkSizes] ([Code], [Name], [PriceAdjustment], [RecipeMultiplier], [DisplayOrder], [Active]) VALUES (N'L', N'Size L (Lớn)', 8000.00, 1.30, 3, 1);
GO

-- 5.4 Topping (6 loại)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Toppings] WHERE [Name] = N'Trân châu đen')   INSERT INTO [dbo].[Toppings] ([Name], [Price], [Active]) VALUES (N'Trân châu đen', 7000.00, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Toppings] WHERE [Name] = N'Trân châu trắng') INSERT INTO [dbo].[Toppings] ([Name], [Price], [Active]) VALUES (N'Trân châu trắng', 8000.00, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Toppings] WHERE [Name] = N'Thạch đào')       INSERT INTO [dbo].[Toppings] ([Name], [Price], [Active]) VALUES (N'Thạch đào', 8000.00, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Toppings] WHERE [Name] = N'Thạch cà phê')    INSERT INTO [dbo].[Toppings] ([Name], [Price], [Active]) VALUES (N'Thạch cà phê', 8000.00, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Toppings] WHERE [Name] = N'Pudding trứng')   INSERT INTO [dbo].[Toppings] ([Name], [Price], [Active]) VALUES (N'Pudding trứng', 10000.00, 1);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Toppings] WHERE [Name] = N'Kem cheese')      INSERT INTO [dbo].[Toppings] ([Name], [Price], [Active]) VALUES (N'Kem cheese', 12000.00, 1);
GO

-- 5.5 Nguyên liệu kho (15 nguyên liệu)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Cà phê rang xay')  INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Cà phê rang xay', N'g', 3000.000, 0, 300.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Sữa đặc')          INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Sữa đặc', N'ml', 4000.000, 0, 500.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Sữa tươi')         INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Sữa tươi', N'ml', 6000.000, 0, 1000.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Bột Matcha')       INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Bột Matcha', N'g', 600.000, 0, 100.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Trà đen')          INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Trà đen', N'g', 2000.000, 0, 250.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Trà Oolong')       INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Trà Oolong', N'g', 1500.000, 0, 250.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Syrup đào')        INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Syrup đào', N'ml', 2000.000, 0, 300.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Đào ngâm')         INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Đào ngâm', N'g', 2000.000, 0, 400.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Vải ngâm')         INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Vải ngâm', N'g', 2000.000, 0, 400.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Hạt sen')          INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Hạt sen', N'g', 1500.000, 0, 300.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Trân châu đen')    INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Trân châu đen', N'g', 3000.000, 0, 500.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Syrup đường')      INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Syrup đường', N'ml', 4000.000, 0, 500.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Kem béo / cheese') INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Kem béo / cheese', N'ml', 2500.000, 0, 400.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Cam tươi')         INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Cam tươi', N'g', 5000.000, 0, 800.000);
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ingredients] WHERE [Name] = N'Dưa hấu tươi')     INSERT INTO [dbo].[Ingredients] ([Name], [Unit], [OnHand], [Reserved], [ReorderThreshold]) VALUES (N'Dưa hấu tươi', N'g', 5000.000, 0, 800.000);
GO

-- 5.6 Thực đơn 14 đồ uống
DECLARE @CatCafe   INT = (SELECT [CategoryId] FROM [dbo].[Categories] WHERE [Name] = N'Cà phê');
DECLARE @CatMilkT  INT = (SELECT [CategoryId] FROM [dbo].[Categories] WHERE [Name] = N'Trà sữa');
DECLARE @CatFruitT INT = (SELECT [CategoryId] FROM [dbo].[Categories] WHERE [Name] = N'Trà trái cây');
DECLARE @CatJuice  INT = (SELECT [CategoryId] FROM [dbo].[Categories] WHERE [Name] = N'Nước ép');
DECLARE @CatMatcha INT = (SELECT [CategoryId] FROM [dbo].[Categories] WHERE [Name] = N'Matcha & Đá xay');

IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Cà phê sữa đá')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Cà phê sữa đá', N'Cà phê phin đậm vị hòa quyện cùng sữa đặc thơm béo và đá viên mát lạnh.', 29000, 1, N'/images/caphesua.jpg', @CatCafe);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Phin đen đá')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Phin đen đá', N'Cà phê phin nguyên chất đậm đà, hương rang mộc chuẩn vị Việt.', 25000, 1, N'/images/caphesua.jpg', @CatCafe);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Bạc xỉu đá')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Bạc xỉu đá', N'Nhiều sữa tươi và sữa đặc béo mịn kết hợp chút cà phê thơm nồng phía trên.', 35000, 1, N'/images/bacxiu.jpg', @CatCafe);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Cà phê muối I-Hutech')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Cà phê muối I-Hutech', N'Cà phê phin đậm vị phủ lớp kem muối béo mặn nhẹ độc đáo.', 39000, 1, N'/images/bacxiu.jpg', @CatCafe);

IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Trà sữa trân châu')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Trà sữa trân châu', N'Trà sữa thơm ngậy vị trà đen cùng trân châu đường đen dẻo mềm.', 42000, 1, N'/images/trasua.jpg', @CatMilkT);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Trà sữa Oolong nướng')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Trà sữa Oolong nướng', N'Hương trà Oolong rang thơm hậu vị ngọt thanh hòa quyện sữa tươi.', 45000, 1, N'/images/trasua.jpg', @CatMilkT);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Trà sữa kem cheese')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Trà sữa kem cheese', N'Trà sữa đậm trà kết hợp lớp kem cheese sánh mịn béo ngậy.', 49000, 1, N'/images/trasua.jpg', @CatMilkT);

IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Trà đào cam sả')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Trà đào cam sả', N'Trà đen ủ lạnh thanh mát kết hợp đào ngâm, cam tươi và hương sả dịu nhẹ.', 39000, 1, N'/images/tradao.jpg', @CatFruitT);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Trà vải hạt sen')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Trà vải hạt sen', N'Trà thanh dịu hòa quyện vị vải ngọt thơm và hạt sen bùi bùi.', 42000, 1, N'/images/travai.jpg', @CatFruitT);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Trà sen vàng thanh mát')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Trà sen vàng thanh mát', N'Trà Oolong hương sen thanh tao kết hợp hạt sen và lớp kem nhẹ.', 45000, 1, N'/images/travai.jpg', @CatFruitT);

IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Nước ép cam tươi')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Nước ép cam tươi', N'Cam tươi vắt nguyên chất mỗi ly, giàu vitamin C và sảng khoái tức thì.', 39000, 1, N'/images/nuocepcam.jpg', @CatJuice);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Nước ép dưa hấu mát lạnh')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Nước ép dưa hấu mát lạnh', N'Dưa hấu đỏ ngọt tự nhiên ép lạnh giải nhiệt cực đã cho ngày nắng.', 35000, 1, N'/images/nuocepduahau.jpg', @CatJuice);

IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Matcha Latte')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Matcha Latte', N'Bột matcha Nhật Bản êm dịu kết hợp cùng sữa tươi thanh béo.', 45000, 1, N'/images/matcha.jpg', @CatMatcha);
IF NOT EXISTS (SELECT 1 FROM [dbo].[MenuItems] WHERE [Name] = N'Matcha kem cheese')
    INSERT INTO [dbo].[MenuItems] ([Name], [Description], [BasePrice], [Active], [ImageUrl], [CategoryId]) VALUES (N'Matcha kem cheese', N'Matcha Uji đậm hương trà xanh phủ lớp kem cheese mịn mượt.', 52000, 1, N'/images/matcha.jpg', @CatMatcha);
GO

-- 5.7 Công thức pha chế size M cho tất cả 14 đồ uống
INSERT INTO [dbo].[Recipes] ([MenuItemId], [Size], [Instructions])
SELECT m.[ItemId], N'M', N'Pha chế chuẩn định lượng I-Hutech cho ' + m.[Name]
FROM [dbo].[MenuItems] m
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[Recipes] r WHERE r.[MenuItemId] = m.[ItemId] AND r.[Size] = N'M'
);
GO

-- Chi tiết nguyên liệu cho từng công thức size M
;WITH RecipeSeed(DrinkName, IngredientName, Amount) AS (
    SELECT N'Cà phê sữa đá',           N'Cà phê rang xay',  25.000 UNION ALL
    SELECT N'Cà phê sữa đá',           N'Sữa đặc',          35.000 UNION ALL
    SELECT N'Phin đen đá',             N'Cà phê rang xay',  25.000 UNION ALL
    SELECT N'Phin đen đá',             N'Syrup đường',      15.000 UNION ALL
    SELECT N'Bạc xỉu đá',              N'Cà phê rang xay',  15.000 UNION ALL
    SELECT N'Bạc xỉu đá',              N'Sữa đặc',          30.000 UNION ALL
    SELECT N'Bạc xỉu đá',              N'Sữa tươi',        120.000 UNION ALL
    SELECT N'Cà phê muối I-Hutech',    N'Cà phê rang xay',  25.000 UNION ALL
    SELECT N'Cà phê muối I-Hutech',    N'Sữa đặc',          25.000 UNION ALL
    SELECT N'Cà phê muối I-Hutech',    N'Kem béo / cheese', 35.000 UNION ALL
    SELECT N'Trà sữa trân châu',       N'Trà đen',          12.000 UNION ALL
    SELECT N'Trà sữa trân châu',       N'Sữa tươi',        150.000 UNION ALL
    SELECT N'Trà sữa trân châu',       N'Trân châu đen',    50.000 UNION ALL
    SELECT N'Trà sữa trân châu',       N'Syrup đường',      25.000 UNION ALL
    SELECT N'Trà sữa Oolong nướng',    N'Trà Oolong',       12.000 UNION ALL
    SELECT N'Trà sữa Oolong nướng',    N'Sữa tươi',        150.000 UNION ALL
    SELECT N'Trà sữa Oolong nướng',    N'Syrup đường',      25.000 UNION ALL
    SELECT N'Trà sữa kem cheese',      N'Trà đen',          12.000 UNION ALL
    SELECT N'Trà sữa kem cheese',      N'Sữa tươi',        140.000 UNION ALL
    SELECT N'Trà sữa kem cheese',      N'Syrup đường',      20.000 UNION ALL
    SELECT N'Trà sữa kem cheese',      N'Kem béo / cheese', 45.000 UNION ALL
    SELECT N'Trà đào cam sả',          N'Trà đen',          10.000 UNION ALL
    SELECT N'Trà đào cam sả',          N'Syrup đào',        30.000 UNION ALL
    SELECT N'Trà đào cam sả',          N'Đào ngâm',         40.000 UNION ALL
    SELECT N'Trà đào cam sả',          N'Syrup đường',      15.000 UNION ALL
    SELECT N'Trà vải hạt sen',         N'Trà đen',          10.000 UNION ALL
    SELECT N'Trà vải hạt sen',         N'Vải ngâm',         45.000 UNION ALL
    SELECT N'Trà vải hạt sen',         N'Hạt sen',          25.000 UNION ALL
    SELECT N'Trà vải hạt sen',         N'Syrup đường',      20.000 UNION ALL
    SELECT N'Trà sen vàng thanh mát',  N'Trà Oolong',       10.000 UNION ALL
    SELECT N'Trà sen vàng thanh mát',  N'Hạt sen',          30.000 UNION ALL
    SELECT N'Trà sen vàng thanh mát',  N'Kem béo / cheese', 35.000 UNION ALL
    SELECT N'Trà sen vàng thanh mát',  N'Syrup đường',      20.000 UNION ALL
    SELECT N'Nước ép cam tươi',        N'Cam tươi',        250.000 UNION ALL
    SELECT N'Nước ép cam tươi',        N'Syrup đường',      15.000 UNION ALL
    SELECT N'Nước ép dưa hấu mát lạnh',N'Dưa hấu tươi',    280.000 UNION ALL
    SELECT N'Nước ép dưa hấu mát lạnh',N'Syrup đường',      10.000 UNION ALL
    SELECT N'Matcha Latte',            N'Bột Matcha',        8.000 UNION ALL
    SELECT N'Matcha Latte',            N'Sữa tươi',        180.000 UNION ALL
    SELECT N'Matcha Latte',            N'Syrup đường',      20.000 UNION ALL
    SELECT N'Matcha kem cheese',       N'Bột Matcha',        8.000 UNION ALL
    SELECT N'Matcha kem cheese',       N'Sữa tươi',        160.000 UNION ALL
    SELECT N'Matcha kem cheese',       N'Syrup đường',      20.000 UNION ALL
    SELECT N'Matcha kem cheese',       N'Kem béo / cheese', 45.000
)
INSERT INTO [dbo].[RecipeItems] ([RecipeId], [IngredientId], [RequiredAmount], [Unit])
SELECT r.[RecipeId], i.[IngredientId], s.Amount, i.[Unit]
FROM RecipeSeed s
INNER JOIN [dbo].[MenuItems]   m ON m.[Name] = s.DrinkName
INNER JOIN [dbo].[Recipes]     r ON r.[MenuItemId] = m.[ItemId] AND r.[Size] = N'M'
INNER JOIN [dbo].[Ingredients] i ON i.[Name] = s.IngredientName
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[RecipeItems] ri
    WHERE ri.[RecipeId] = r.[RecipeId] AND ri.[IngredientId] = i.[IngredientId]
);
GO

-- 5.8 Mã giảm giá mẫu (2 mã)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Coupons] WHERE [Code] = N'WELCOME10')
    INSERT INTO [dbo].[Coupons] ([Code], [Percentage], [ValidFrom], [ValidTo], [MinOrderValue])
    VALUES (N'WELCOME10', 10.00, DATEADD(DAY, -1, GETUTCDATE()), DATEADD(DAY, 90, GETUTCDATE()), 50000.00);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Coupons] WHERE [Code] = N'IHUTECH15')
    INSERT INTO [dbo].[Coupons] ([Code], [Percentage], [ValidFrom], [ValidTo], [MinOrderValue])
    VALUES (N'IHUTECH15', 15.00, DATEADD(DAY, -1, GETUTCDATE()), DATEADD(DAY, 90, GETUTCDATE()), 100000.00);
GO

PRINT N'=== Khởi tạo Database DrinkStoreDb (I-Hutech) thành công! ===';
GO
