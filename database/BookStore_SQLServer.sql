-- ============================================================
-- HỆ THỐNG QUẢN LÝ CỬA HÀNG SÁCH - SQL Server (T-SQL)
-- Gồm: tạo CSDL, bảng, ràng buộc, dữ liệu mẫu, view và thủ tục báo cáo
-- ============================================================
IF DB_ID(N'BookStoreDB') IS NULL CREATE DATABASE BookStoreDB;
GO
USE BookStoreDB;
GO

CREATE TABLE dbo.Roles (
    RoleId   INT NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE
);
CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    RoleId       INT NOT NULL CONSTRAINT FK_Users_Roles REFERENCES dbo.Roles(RoleId),
    IsActive     BIT NOT NULL CONSTRAINT DF_Users_Active DEFAULT 1
);
CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) CONSTRAINT PK_Categories PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);
CREATE TABLE dbo.Books (
    BookId     INT IDENTITY(1,1) CONSTRAINT PK_Books PRIMARY KEY,
    Code       NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Books_Code UNIQUE,
    Title      NVARCHAR(200) NOT NULL,
    Author     NVARCHAR(100) NOT NULL DEFAULT N'',
    Publisher  NVARCHAR(100) NOT NULL DEFAULT N'',
    CategoryId INT NOT NULL CONSTRAINT FK_Books_Categories REFERENCES dbo.Categories(CategoryId),
    SalePrice  BIGINT NOT NULL CONSTRAINT CK_Books_Price CHECK (SalePrice >= 0),
    Quantity   INT NOT NULL DEFAULT 0 CONSTRAINT CK_Books_Qty CHECK (Quantity >= 0),
    IsActive   BIT NOT NULL DEFAULT 1
);
CREATE TABLE dbo.PriceHistory (
    HistoryId INT IDENTITY(1,1) CONSTRAINT PK_PriceHistory PRIMARY KEY,
    BookId    INT NOT NULL CONSTRAINT FK_PriceHistory_Books REFERENCES dbo.Books(BookId) ON DELETE CASCADE,
    OldPrice  BIGINT NOT NULL,
    NewPrice  BIGINT NOT NULL,
    ChangedAt DATETIME2(0) NOT NULL,
    UserId    INT NOT NULL CONSTRAINT FK_PriceHistory_Users REFERENCES dbo.Users(UserId)
);
CREATE TABLE dbo.Suppliers (
    SupplierId INT IDENTITY(1,1) CONSTRAINT PK_Suppliers PRIMARY KEY,
    Name       NVARCHAR(150) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE,
    Phone      NVARCHAR(20)  NOT NULL DEFAULT N'',
    Address    NVARCHAR(200) NOT NULL DEFAULT N''
);
CREATE TABLE dbo.ImportReceipts (
    ReceiptId   INT IDENTITY(1,1) CONSTRAINT PK_ImportReceipts PRIMARY KEY,
    SupplierId  INT NOT NULL CONSTRAINT FK_Receipts_Suppliers REFERENCES dbo.Suppliers(SupplierId),
    UserId      INT NOT NULL CONSTRAINT FK_Receipts_Users REFERENCES dbo.Users(UserId),
    CreatedAt   DATETIME2(0) NOT NULL,
    TotalAmount BIGINT NOT NULL CHECK (TotalAmount >= 0)
);
CREATE TABLE dbo.ImportDetails (
    ReceiptId INT NOT NULL CONSTRAINT FK_ImportDetails_Receipts REFERENCES dbo.ImportReceipts(ReceiptId) ON DELETE CASCADE,
    BookId    INT NOT NULL CONSTRAINT FK_ImportDetails_Books REFERENCES dbo.Books(BookId),
    Quantity  INT NOT NULL CHECK (Quantity > 0),
    UnitCost  BIGINT NOT NULL CHECK (UnitCost >= 0),
    CONSTRAINT PK_ImportDetails PRIMARY KEY (ReceiptId, BookId)
);
CREATE TABLE dbo.Invoices (
    InvoiceId     INT IDENTITY(1,1) CONSTRAINT PK_Invoices PRIMARY KEY,
    UserId        INT NOT NULL CONSTRAINT FK_Invoices_Users REFERENCES dbo.Users(UserId),
    CustomerName  NVARCHAR(100) NOT NULL DEFAULT N'',
    CreatedAt     DATETIME2(0) NOT NULL,
    TotalAmount   BIGINT NOT NULL CHECK (TotalAmount >= 0),
    PaymentMethod VARCHAR(10) NOT NULL CHECK (PaymentMethod IN ('CASH','TRANSFER','CARD')),
    AmountPaid    BIGINT NOT NULL,
    ChangeAmount  BIGINT NOT NULL CHECK (ChangeAmount >= 0),
    CONSTRAINT CK_Invoices_Payment CHECK (AmountPaid - ChangeAmount = TotalAmount)
);
CREATE TABLE dbo.InvoiceDetails (
    InvoiceId INT NOT NULL CONSTRAINT FK_InvoiceDetails_Invoices REFERENCES dbo.Invoices(InvoiceId) ON DELETE CASCADE,
    BookId    INT NOT NULL CONSTRAINT FK_InvoiceDetails_Books REFERENCES dbo.Books(BookId),
    Quantity  INT NOT NULL CHECK (Quantity > 0),
    UnitPrice BIGINT NOT NULL CHECK (UnitPrice >= 0),
    CONSTRAINT PK_InvoiceDetails PRIMARY KEY (InvoiceId, BookId)
);
CREATE INDEX IX_Books_Category ON dbo.Books(CategoryId);
CREATE INDEX IX_Invoices_CreatedAt ON dbo.Invoices(CreatedAt);
CREATE INDEX IX_InvoiceDetails_Book ON dbo.InvoiceDetails(BookId);
CREATE INDEX IX_ImportDetails_Book ON dbo.ImportDetails(BookId);
GO

-- Dữ liệu mẫu. Tài khoản: admin/admin123, kho/kho123, banhang/banhang123
-- Mật khẩu lưu dạng PBKDF2-SHA256 (số vòng:salt:hash)
INSERT INTO dbo.Roles (RoleId, RoleName) VALUES
    (1, N'Admin'),
    (2, N'Warehouse'),
    (3, N'Sales');

SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId, Username, PasswordHash, FullName, RoleId) VALUES
    (1, N'admin', N'100000:qoyrE53Ebv75Unv5cEnNVQ==:S+z91AZxYOVkJQyjHXIlx5VzXD8e4um1v4LqcAW9wqY=', N'Quản trị viên', 1),
    (2, N'kho', N'100000:ta1Z9F85YDt2+AYxSwFzbQ==:BVUc88f+RK5ClPj8Eahu6Ju2bO30Tz14jWkTRM47dsU=', N'Nhân viên kho', 2),
    (3, N'banhang', N'100000:NSvoiFASTFkTbdC6O/Cvtg==:ZoSLbQiGlNaLriwskfBQLCem5/Ooiu2zKKBWNO8gG24=', N'Nhân viên bán hàng', 3);
SET IDENTITY_INSERT dbo.Users OFF;

SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories (CategoryId, Name) VALUES
    (1, N'Văn học'),
    (2, N'Công nghệ thông tin'),
    (3, N'Kinh tế'),
    (4, N'Thiếu nhi');
SET IDENTITY_INSERT dbo.Categories OFF;

SET IDENTITY_INSERT dbo.Suppliers ON;
INSERT INTO dbo.Suppliers (SupplierId, Name, Phone, Address) VALUES
    (1, N'Công ty Phát hành sách Phương Nam', N'02838000001', N'TP. Hồ Chí Minh'),
    (2, N'Nhà sách Fahasa', N'02838000002', N'TP. Hồ Chí Minh');
SET IDENTITY_INSERT dbo.Suppliers OFF;

SET IDENTITY_INSERT dbo.Books ON;
INSERT INTO dbo.Books (BookId, Code, Title, Author, Publisher, CategoryId, SalePrice, Quantity) VALUES
    (1, N'VH001', N'Dế Mèn phiêu lưu ký', N'Tô Hoài', N'Kim Đồng', 4, 55000, 40),
    (2, N'VH002', N'Số đỏ', N'Vũ Trọng Phụng', N'Văn học', 1, 72000, 25),
    (3, N'VH003', N'Tắt đèn', N'Ngô Tất Tố', N'Văn học', 1, 60000, 4),
    (4, N'IT001', N'Lập trình C# căn bản', N'Phạm Văn A', N'Giáo dục', 2, 120000, 30),
    (5, N'IT002', N'Cơ sở dữ liệu', N'Nguyễn Văn B', N'ĐHQG', 2, 95000, 18),
    (6, N'KT001', N'Kinh tế học vi mô', N'Trần Thị C', N'Kinh tế', 3, 110000, 12),
    (7, N'TN001', N'Truyện cổ tích Việt Nam', N'Nhiều tác giả', N'Kim Đồng', 4, 48000, 0);
SET IDENTITY_INSERT dbo.Books OFF;

SET IDENTITY_INSERT dbo.ImportReceipts ON;
INSERT INTO dbo.ImportReceipts (ReceiptId, SupplierId, UserId, CreatedAt, TotalAmount) VALUES
    (1, 1, 2, N'2026-10-05 09:00:00', 4070000),
    (2, 2, 2, N'2026-11-02 14:30:00', 1000000);
SET IDENTITY_INSERT dbo.ImportReceipts OFF;

INSERT INTO dbo.ImportDetails (ReceiptId, BookId, Quantity, UnitCost) VALUES
    (1, 1, 40, 38000),
    (1, 4, 30, 85000),
    (2, 2, 20, 50000);

SET IDENTITY_INSERT dbo.Invoices ON;
INSERT INTO dbo.Invoices (InvoiceId, UserId, CustomerName, CreatedAt, TotalAmount, PaymentMethod, AmountPaid, ChangeAmount) VALUES
    (1, 3, N'Lê Minh', N'2026-10-12 10:15:00', 230000, N'CASH', 250000, 20000),
    (2, 3, N'Khách lẻ', N'2026-11-08 16:40:00', 216000, N'TRANSFER', 216000, 0),
    (3, 3, N'Hoàng Anh', N'2026-11-20 11:05:00', 370000, N'CARD', 370000, 0);
SET IDENTITY_INSERT dbo.Invoices OFF;

INSERT INTO dbo.InvoiceDetails (InvoiceId, BookId, Quantity, UnitPrice) VALUES
    (1, 1, 2, 55000),
    (1, 4, 1, 120000),
    (2, 2, 3, 72000),
    (3, 1, 5, 55000),
    (3, 5, 1, 95000);
GO

-- ============ VIEW / THỦ TỤC BÁO CÁO ============
CREATE VIEW dbo.vw_Inventory AS
    SELECT b.Code, b.Title, c.Name AS CategoryName, b.Quantity, b.SalePrice,
           b.Quantity * b.SalePrice AS StockValue
    FROM dbo.Books b JOIN dbo.Categories c ON c.CategoryId = b.CategoryId
    WHERE b.IsActive = 1;
GO

CREATE PROCEDURE dbo.sp_RevenueByDay @From DATE, @To DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST(CreatedAt AS DATE) AS SaleDate, COUNT(*) AS InvoiceCount, SUM(TotalAmount) AS Revenue
    FROM dbo.Invoices
    WHERE CreatedAt >= @From AND CreatedAt < DATEADD(DAY, 1, @To)
    GROUP BY CAST(CreatedAt AS DATE)
    ORDER BY SaleDate;
END
GO

CREATE PROCEDURE dbo.sp_BestSellers @From DATE, @To DATE, @Top INT = 10 AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top) b.Code, b.Title, SUM(d.Quantity) AS SoldQuantity,
           SUM(d.Quantity * d.UnitPrice) AS Revenue
    FROM dbo.InvoiceDetails d
    JOIN dbo.Invoices i ON i.InvoiceId = d.InvoiceId
    JOIN dbo.Books b ON b.BookId = d.BookId
    WHERE i.CreatedAt >= @From AND i.CreatedAt < DATEADD(DAY, 1, @To)
    GROUP BY b.Code, b.Title
    ORDER BY SoldQuantity DESC, Revenue DESC, b.Code;
END
GO
