-- ============================================================
--  KhoGa_Database.sql
--  Dự án: ASP.NET Core 8 MVC - Cửa hàng trực tuyến
--  Mô tả: Script tạo toàn bộ cấu trúc và dữ liệu database
--  Chạy bằng: SQL Server Management Studio (SSMS) hoặc sqlcmd
--  Server mặc định: (localdb)\MSSQLLocalDB
-- ============================================================

-- Bắt buộc để tạo filtered index (Identity dùng WHERE IS NOT NULL)
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- ============================================================
-- PHẦN 1: TẠO DATABASE
-- ============================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'KhoGa')
BEGIN
    CREATE DATABASE [KhoGa];
    PRINT N'Database KhoGa đã được tạo.';
END
ELSE
    PRINT N'Database KhoGa đã tồn tại, tiếp tục...';
GO

USE [KhoGa];
GO

-- ============================================================
-- PHẦN 2: XÓA BẢNG CŨ NẾU CÓ (thứ tự theo FK)
-- ============================================================
IF OBJECT_ID('AspNetUserTokens',  'U') IS NOT NULL DROP TABLE [AspNetUserTokens];
IF OBJECT_ID('AspNetUserRoles',   'U') IS NOT NULL DROP TABLE [AspNetUserRoles];
IF OBJECT_ID('AspNetUserLogins',  'U') IS NOT NULL DROP TABLE [AspNetUserLogins];
IF OBJECT_ID('AspNetUserClaims',  'U') IS NOT NULL DROP TABLE [AspNetUserClaims];
IF OBJECT_ID('AspNetRoleClaims',  'U') IS NOT NULL DROP TABLE [AspNetRoleClaims];
IF OBJECT_ID('ProductImages',     'U') IS NOT NULL DROP TABLE [ProductImages];
IF OBJECT_ID('Products',          'U') IS NOT NULL DROP TABLE [Products];
IF OBJECT_ID('Categories',        'U') IS NOT NULL DROP TABLE [Categories];
IF OBJECT_ID('AspNetUsers',       'U') IS NOT NULL DROP TABLE [AspNetUsers];
IF OBJECT_ID('AspNetRoles',       'U') IS NOT NULL DROP TABLE [AspNetRoles];
IF OBJECT_ID('__EFMigrationsHistory','U') IS NOT NULL DROP TABLE [__EFMigrationsHistory];
GO

-- ============================================================
-- PHẦN 3: TẠO BẢNG
-- ============================================================

-- Lịch sử migration (EF Core dùng nội bộ)
CREATE TABLE [__EFMigrationsHistory] (
    [MigrationId]    NVARCHAR(150) NOT NULL,
    [ProductVersion] NVARCHAR(32)  NOT NULL,
    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
);
GO

-- Bảng Roles (ASP.NET Core Identity)
CREATE TABLE [AspNetRoles] (
    [Id]               NVARCHAR(450) NOT NULL,
    [Name]             NVARCHAR(256) NULL,
    [NormalizedName]   NVARCHAR(256) NULL,
    [ConcurrencyStamp] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName])
    WHERE [NormalizedName] IS NOT NULL;
GO

-- Bảng Users (ASP.NET Core Identity + ApplicationUser)
CREATE TABLE [AspNetUsers] (
    [Id]                   NVARCHAR(450)  NOT NULL,
    -- Thuộc tính mở rộng của ApplicationUser
    [FullName]             NVARCHAR(MAX)  NULL,
    [Address]              NVARCHAR(MAX)  NULL,
    [Age]                  INT            NOT NULL DEFAULT 0,
    -- Thuộc tính Identity chuẩn
    [UserName]             NVARCHAR(256)  NULL,
    [NormalizedUserName]   NVARCHAR(256)  NULL,
    [Email]                NVARCHAR(256)  NULL,
    [NormalizedEmail]      NVARCHAR(256)  NULL,
    [EmailConfirmed]       BIT            NOT NULL DEFAULT 0,
    [PasswordHash]         NVARCHAR(MAX)  NULL,
    [SecurityStamp]        NVARCHAR(MAX)  NULL,
    [ConcurrencyStamp]     NVARCHAR(MAX)  NULL,
    [PhoneNumber]          NVARCHAR(MAX)  NULL,
    [PhoneNumberConfirmed] BIT            NOT NULL DEFAULT 0,
    [TwoFactorEnabled]     BIT            NOT NULL DEFAULT 0,
    [LockoutEnd]           DATETIMEOFFSET NULL,
    [LockoutEnabled]       BIT            NOT NULL DEFAULT 1,
    [AccessFailedCount]    INT            NOT NULL DEFAULT 0,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
CREATE INDEX [EmailIndex]
    ON [AspNetUsers] ([NormalizedEmail]);
CREATE UNIQUE INDEX [UserNameIndex]
    ON [AspNetUsers] ([NormalizedUserName])
    WHERE [NormalizedUserName] IS NOT NULL;
GO

-- Bảng Role Claims
CREATE TABLE [AspNetRoleClaims] (
    [Id]         INT           IDENTITY(1,1) NOT NULL,
    [RoleId]     NVARCHAR(450) NOT NULL,
    [ClaimType]  NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId]
        FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

-- Bảng User Claims
CREATE TABLE [AspNetUserClaims] (
    [Id]         INT           IDENTITY(1,1) NOT NULL,
    [UserId]     NVARCHAR(450) NOT NULL,
    [ClaimType]  NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId]
        FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

-- Bảng User Logins (external providers)
CREATE TABLE [AspNetUserLogins] (
    [LoginProvider]       NVARCHAR(450) NOT NULL,
    [ProviderKey]         NVARCHAR(450) NOT NULL,
    [ProviderDisplayName] NVARCHAR(MAX) NULL,
    [UserId]              NVARCHAR(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId]
        FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

-- Bảng User Roles (mapping nhiều-nhiều)
CREATE TABLE [AspNetUserRoles] (
    [UserId] NVARCHAR(450) NOT NULL,
    [RoleId] NVARCHAR(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId]
        FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId]
        FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

-- Bảng User Tokens (2FA, password reset, v.v.)
CREATE TABLE [AspNetUserTokens] (
    [UserId]        NVARCHAR(450) NOT NULL,
    [LoginProvider] NVARCHAR(450) NOT NULL,
    [Name]          NVARCHAR(450) NOT NULL,
    [Value]         NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId]
        FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
GO

-- Bảng Danh mục sản phẩm
CREATE TABLE [Categories] (
    [Id]   INT          IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);
GO

-- Bảng Sản phẩm
CREATE TABLE [Products] (
    [Id]          INT            IDENTITY(1,1) NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    [Price]       DECIMAL(18,2)  NOT NULL,
    [Description] NVARCHAR(500)  NULL,
    [CategoryId]  INT            NOT NULL,
    [ImageUrl]    NVARCHAR(MAX)  NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Categories_CategoryId]
        FOREIGN KEY ([CategoryId]) REFERENCES [Categories]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
GO

-- Bảng Ảnh phụ sản phẩm
CREATE TABLE [ProductImages] (
    [Id]        INT           IDENTITY(1,1) NOT NULL,
    [Url]       NVARCHAR(MAX) NOT NULL,
    [ProductId] INT           NOT NULL,
    CONSTRAINT [PK_ProductImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductImages_Products_ProductId]
        FOREIGN KEY ([ProductId]) REFERENCES [Products]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_ProductImages_ProductId] ON [ProductImages] ([ProductId]);
GO

-- ============================================================
-- PHẦN 4: GHI NHẬN MIGRATION
-- ============================================================
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260319075945_InitialCreate', N'8.0.25');
GO

-- ============================================================
-- PHẦN 5: DỮ LIỆU - ROLES
-- ============================================================
INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES
(N'f02ba68b-32c1-4061-a1b3-9d6370e0314d', N'Admin',    N'ADMIN',    NULL),
(N'f6bcf8c4-003b-4661-a2cb-aa3193c57782', N'Company',  N'COMPANY',  NULL),
(N'f376efe4-f7c0-4834-8169-7882cc105bba', N'Customer', N'CUSTOMER', NULL),
(N'c3565d69-dd7d-4c3c-b523-db394f705934', N'Employee', N'EMPLOYEE', NULL);
GO

-- ============================================================
-- PHẦN 6: DỮ LIỆU - USERS
-- Mật khẩu đã được hash bởi ASP.NET Core Identity
-- Không thể khôi phục mật khẩu gốc từ hash
-- Để đặt lại: xóa user → đăng ký lại qua giao diện web
-- ============================================================
INSERT INTO [AspNetUsers] (
    [Id], [FullName], [Address], [Age],
    [UserName], [NormalizedUserName], [Email], [NormalizedEmail],
    [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
    [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled],
    [LockoutEnd], [LockoutEnabled], [AccessFailedCount]
) VALUES
(
    N'207b65ee-1d95-42ab-a8df-bb854d1e2180',
    N'Nguyen Phong', N'123', 21,
    N'tkhanh6728732@gmail.com', N'TKHANH6728732@GMAIL.COM',
    N'tkhanh6728732@gmail.com', N'TKHANH6728732@GMAIL.COM',
    0,
    N'AQAAAAIAAYagAAAAEABBAQtkYyaW2CTzx0cReNfd34j9LT7+ItFV8VmeXVKKUn5xqMw4Gxyrvbu0syy0fQ==',
    N'UNUFMD6MN5VULJKOJONTNTJ2JUDMTT2H',
    N'31e88f2f-f4bd-45a0-b65e-6474f5fdc1a0',
    NULL, 0, 0, NULL, 1, 0
),
(
    N'36d5b8ca-6dd4-4a41-b8e3-5b8d753e2193',
    N'Nguyen Phong', N'123', 21,
    N'tkhanh672873@gmail.com', N'TKHANH672873@GMAIL.COM',
    N'tkhanh672873@gmail.com', N'TKHANH672873@GMAIL.COM',
    0,
    N'AQAAAAIAAYagAAAAECoJ1XCC/YD0eO20bSUPHCmNUf26oMAqQ2ZCqPjEsCqlWD+8lyimp4a9n4UgRn2Fdw==',
    N'O64XNE7FHT4SBZ6DFO3OLQAL2HZFXWUK',
    N'767a81b7-92c0-4c7c-957c-8c6fec0a954a',
    NULL, 0, 0, NULL, 1, 0
),
(
    N'b878766d-c3c9-474f-81c0-4c97f5e94811',
    N'Nguyen Phong', N'123', 21,
    N'nguyenhuyen203060@gmail.com', N'NGUYENHUYEN203060@GMAIL.COM',
    N'nguyenhuyen203060@gmail.com', N'NGUYENHUYEN203060@GMAIL.COM',
    0,
    N'AQAAAAIAAYagAAAAEDBT3XfCr9/ZpOaM2HiUDteT3NeiwGZh3FpJ/9h/ToCUyrQraksSVprwv6nZpsIf/Q==',
    N'KCLPKEY5XDQQI4HUSIRBESMW475ITXQF',
    N'c033ffe9-52d6-4afd-bd20-a641c88ec966',
    NULL, 0, 0, NULL, 1, 0
);
GO

-- ============================================================
-- PHẦN 7: DỮ LIỆU - USER ROLES
-- tkhanh6728732  → Admin
-- tkhanh672873   → Customer
-- nguyenhuyen    → Customer
-- ============================================================
INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES
(N'207b65ee-1d95-42ab-a8df-bb854d1e2180', N'f02ba68b-32c1-4061-a1b3-9d6370e0314d'),  -- Admin
(N'36d5b8ca-6dd4-4a41-b8e3-5b8d753e2193', N'f376efe4-f7c0-4834-8169-7882cc105bba'),  -- Customer
(N'b878766d-c3c9-474f-81c0-4c97f5e94811', N'f376efe4-f7c0-4834-8169-7882cc105bba'); -- Customer
GO

-- ============================================================
-- PHẦN 8: DỮ LIỆU - DANH MỤC
-- ============================================================
SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([Id], [Name]) VALUES
(1, N'Điện thoại'),
(2, N'Laptop'),
(3, N'Máy tính bảng'),
(4, N'Phụ kiện');
SET IDENTITY_INSERT [Categories] OFF;
GO

-- ============================================================
-- PHẦN 9: DỮ LIỆU - SẢN PHẨM
-- ============================================================
SET IDENTITY_INSERT [Products] ON;
INSERT INTO [Products] ([Id], [Name], [Price], [Description], [CategoryId], [ImageUrl]) VALUES
(1, N'iPhone 15',          22990000.00, N'Điện thoại Apple iPhone 15 128GB',          1, NULL),
(2, N'Samsung Galaxy S24', 19990000.00, N'Điện thoại Samsung Galaxy S24 256GB',        1, NULL),
(3, N'MacBook Air M3',     27990000.00, N'Laptop Apple MacBook Air M3 13 inch',         2, NULL),
(4, N'iPad Pro M4',        29990000.00, N'Máy tính bảng Apple iPad Pro M4 11 inch',     3, NULL),
(5, N'AirPods Pro 2',       5990000.00, N'Tai nghe không dây Apple AirPods Pro 2',      4, NULL);
SET IDENTITY_INSERT [Products] OFF;
GO

-- ============================================================
-- PHẦN 10: KIỂM TRA KẾT QUẢ
-- ============================================================
PRINT N'';
PRINT N'===== KIỂM TRA KẾT QUẢ =====';

SELECT N'__EFMigrationsHistory' AS [Bảng], COUNT(*) AS [Số bản ghi] FROM [__EFMigrationsHistory]
UNION ALL SELECT N'AspNetRoles',      COUNT(*) FROM [AspNetRoles]
UNION ALL SELECT N'AspNetUsers',      COUNT(*) FROM [AspNetUsers]
UNION ALL SELECT N'AspNetUserRoles',  COUNT(*) FROM [AspNetUserRoles]
UNION ALL SELECT N'Categories',       COUNT(*) FROM [Categories]
UNION ALL SELECT N'Products',         COUNT(*) FROM [Products]
UNION ALL SELECT N'ProductImages',    COUNT(*) FROM [ProductImages];

PRINT N'';
PRINT N'===== DANH SÁCH USER VÀ ROLE =====';
SELECT
    u.Email         AS [Email],
    u.FullName      AS [Họ tên],
    u.Age           AS [Tuổi],
    r.Name          AS [Role]
FROM [AspNetUsers] u
LEFT JOIN [AspNetUserRoles] ur ON u.Id = ur.UserId
LEFT JOIN [AspNetRoles]     r  ON ur.RoleId = r.Id
ORDER BY r.Name, u.Email;
GO
