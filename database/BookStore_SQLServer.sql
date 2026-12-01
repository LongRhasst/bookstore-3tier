-- ============================================================
-- HỆ THỐNG QUẢN LÝ CỬA HÀNG SÁCH - SQL Server (T-SQL)
-- Gồm: tạo CSDL, bảng, ràng buộc, dữ liệu mẫu, view và thủ tục báo cáo
-- ============================================================
IF DB_ID(N'BookStoreDB') IS NULL CREATE DATABASE BookStoreDB;
GO
USE BookStoreDB;
GO

CREATE TABLE dbo.VaiTro (
    [MaVaiTro]   INT NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    [TenVaiTro] NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE
);
CREATE TABLE dbo.NguoiDung (
    [MaNguoiDung]       INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    [TenDangNhap]     NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    [MatKhauBam] NVARCHAR(200) NOT NULL,
    [HoTen]     NVARCHAR(100) NOT NULL,
    [MaVaiTro]       INT NOT NULL CONSTRAINT FK_Users_Roles REFERENCES dbo.VaiTro([MaVaiTro]),
    [DangHoatDong]     BIT NOT NULL CONSTRAINT DF_Users_Active DEFAULT 1
);
CREATE TABLE dbo.TheLoai (
    [MaTheLoai] INT IDENTITY(1,1) CONSTRAINT PK_Categories PRIMARY KEY,
    [TenTheLoai]       NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);
CREATE TABLE dbo.Sach (
    [MaSachId]     INT IDENTITY(1,1) CONSTRAINT PK_Books PRIMARY KEY,
    [MaSach]       NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Books_Code UNIQUE,
    [TenSach]      NVARCHAR(200) NOT NULL,
    [TacGia]      NVARCHAR(100) NOT NULL DEFAULT N'',
    [NhaXuatBan]  NVARCHAR(100) NOT NULL DEFAULT N'',
    [MaTheLoai] INT NOT NULL CONSTRAINT FK_Books_Categories REFERENCES dbo.TheLoai([MaTheLoai]),
    [GiaBan]    BIGINT NOT NULL CONSTRAINT CK_Books_Price CHECK ([GiaBan] >= 0),
    [SoLuongTon]   INT NOT NULL DEFAULT 0 CONSTRAINT CK_Books_Qty CHECK ([SoLuongTon] >= 0),
    [DangKinhDoanh]   BIT NOT NULL DEFAULT 1
);
CREATE TABLE dbo.LichSuGia (
    [MaLichSuGia] INT IDENTITY(1,1) CONSTRAINT PK_PriceHistory PRIMARY KEY,
    [MaSachId]    INT NOT NULL CONSTRAINT FK_PriceHistory_Books REFERENCES dbo.Sach([MaSachId]) ON DELETE CASCADE,
    [GiaCu]  BIGINT NOT NULL,
    [GiaMoi]  BIGINT NOT NULL,
    [ThoiGianThayDoi] DATETIME2(0) NOT NULL,
    [MaNguoiDung]    INT NOT NULL CONSTRAINT FK_PriceHistory_Users REFERENCES dbo.NguoiDung([MaNguoiDung])
);
CREATE TABLE dbo.NhaCungCap (
    [MaNhaCungCap] INT IDENTITY(1,1) CONSTRAINT PK_Suppliers PRIMARY KEY,
    [TenNhaCungCap]       NVARCHAR(150) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE,
    [SoDienThoai]      NVARCHAR(20)  NOT NULL DEFAULT N'',
    [DiaChi]    NVARCHAR(200) NOT NULL DEFAULT N''
);
CREATE TABLE dbo.PhieuNhap (
    [MaPhieuNhap]   INT IDENTITY(1,1) CONSTRAINT PK_ImportReceipts PRIMARY KEY,
    [MaNhaCungCap]  INT NOT NULL CONSTRAINT FK_Receipts_Suppliers REFERENCES dbo.NhaCungCap([MaNhaCungCap]),
    [MaNguoiDung]      INT NOT NULL CONSTRAINT FK_Receipts_Users REFERENCES dbo.NguoiDung([MaNguoiDung]),
    [NgayTao]   DATETIME2(0) NOT NULL,
    [TongTien] BIGINT NOT NULL CHECK ([TongTien] >= 0)
);
CREATE TABLE dbo.ChiTietPhieuNhap (
    [MaPhieuNhap] INT NOT NULL CONSTRAINT FK_ImportDetails_Receipts REFERENCES dbo.PhieuNhap([MaPhieuNhap]) ON DELETE CASCADE,
    [MaSachId]    INT NOT NULL CONSTRAINT FK_ImportDetails_Books REFERENCES dbo.Sach([MaSachId]),
    [SoLuong]  INT NOT NULL CHECK ([SoLuong] > 0),
    [DonGiaNhap]  BIGINT NOT NULL CHECK ([DonGiaNhap] >= 0),
    CONSTRAINT PK_ImportDetails PRIMARY KEY ([MaPhieuNhap], [MaSachId])
);
CREATE TABLE dbo.HoaDon (
    [MaHoaDon]     INT IDENTITY(1,1) CONSTRAINT PK_Invoices PRIMARY KEY,
    [MaNguoiDung]        INT NOT NULL CONSTRAINT FK_Invoices_Users REFERENCES dbo.NguoiDung([MaNguoiDung]),
    [TenKhachHang]  NVARCHAR(100) NOT NULL DEFAULT N'',
    [NgayTao]     DATETIME2(0) NOT NULL,
    [TongTien]   BIGINT NOT NULL CHECK ([TongTien] >= 0),
    [PhuongThucThanhToan] VARCHAR(10) NOT NULL CHECK ([PhuongThucThanhToan] IN ('CASH','TRANSFER','CARD')),
    [TienKhachDua]    BIGINT NOT NULL,
    [TienThua]  BIGINT NOT NULL CHECK ([TienThua] >= 0),
    CONSTRAINT CK_Invoices_Payment CHECK ([TienKhachDua] - [TienThua] = [TongTien])
);
CREATE TABLE dbo.ChiTietHoaDon (
    [MaHoaDon] INT NOT NULL CONSTRAINT FK_InvoiceDetails_Invoices REFERENCES dbo.HoaDon([MaHoaDon]) ON DELETE CASCADE,
    [MaSachId]    INT NOT NULL CONSTRAINT FK_InvoiceDetails_Books REFERENCES dbo.Sach([MaSachId]),
    [SoLuong]  INT NOT NULL CHECK ([SoLuong] > 0),
    [DonGiaBan] BIGINT NOT NULL CHECK ([DonGiaBan] >= 0),
    CONSTRAINT PK_InvoiceDetails PRIMARY KEY ([MaHoaDon], [MaSachId])
);
CREATE INDEX IX_Books_Category ON dbo.Sach([MaTheLoai]);
CREATE INDEX IX_Invoices_CreatedAt ON dbo.HoaDon([NgayTao]);
CREATE INDEX IX_InvoiceDetails_Book ON dbo.ChiTietHoaDon([MaSachId]);
CREATE INDEX IX_ImportDetails_Book ON dbo.ChiTietPhieuNhap([MaSachId]);
GO

-- Dữ liệu mẫu. Tài khoản: admin/admin123, kho/kho123, banhang/banhang123
-- Mật khẩu lưu dạng PBKDF2-SHA256 (số vòng:salt:hash)
INSERT INTO dbo.VaiTro ([MaVaiTro], [TenVaiTro]) VALUES
    (1, N'Admin'),
    (2, N'Warehouse'),
    (3, N'Sales');

SET IDENTITY_INSERT dbo.NguoiDung ON;
INSERT INTO dbo.NguoiDung ([MaNguoiDung], [TenDangNhap], [MatKhauBam], [HoTen], [MaVaiTro]) VALUES
    (1, N'admin', N'100000:qoyrE53Ebv75Unv5cEnNVQ==:S+z91AZxYOVkJQyjHXIlx5VzXD8e4um1v4LqcAW9wqY=', N'Quản trị viên', 1),
    (2, N'kho', N'100000:ta1Z9F85YDt2+AYxSwFzbQ==:BVUc88f+RK5ClPj8Eahu6Ju2bO30Tz14jWkTRM47dsU=', N'Nhân viên kho', 2),
    (3, N'banhang', N'100000:NSvoiFASTFkTbdC6O/Cvtg==:ZoSLbQiGlNaLriwskfBQLCem5/Ooiu2zKKBWNO8gG24=', N'Nhân viên bán hàng', 3);
SET IDENTITY_INSERT dbo.NguoiDung OFF;

SET IDENTITY_INSERT dbo.TheLoai ON;
INSERT INTO dbo.TheLoai ([MaTheLoai], [TenTheLoai]) VALUES
    (1, N'Văn học'),
    (2, N'Công nghệ thông tin'),
    (3, N'Kinh tế'),
    (4, N'Thiếu nhi');
SET IDENTITY_INSERT dbo.TheLoai OFF;

SET IDENTITY_INSERT dbo.NhaCungCap ON;
INSERT INTO dbo.NhaCungCap ([MaNhaCungCap], [TenNhaCungCap], [SoDienThoai], [DiaChi]) VALUES
    (1, N'Công ty Phát hành sách Phương Nam', N'02838000001', N'TP. Hồ Chí Minh'),
    (2, N'Nhà sách Fahasa', N'02838000002', N'TP. Hồ Chí Minh');
SET IDENTITY_INSERT dbo.NhaCungCap OFF;

SET IDENTITY_INSERT dbo.Sach ON;
INSERT INTO dbo.Sach ([MaSachId], [MaSach], [TenSach], [TacGia], [NhaXuatBan], [MaTheLoai], [GiaBan], [SoLuongTon]) VALUES
    (1, N'VH001', N'Dế Mèn phiêu lưu ký', N'Tô Hoài', N'Kim Đồng', 4, 55000, 40),
    (2, N'VH002', N'Số đỏ', N'Vũ Trọng Phụng', N'Văn học', 1, 72000, 25),
    (3, N'VH003', N'Tắt đèn', N'Ngô Tất Tố', N'Văn học', 1, 60000, 4),
    (4, N'IT001', N'Lập trình C# căn bản', N'Phạm Văn A', N'Giáo dục', 2, 120000, 30),
    (5, N'IT002', N'Cơ sở dữ liệu', N'Nguyễn Văn B', N'ĐHQG', 2, 95000, 18),
    (6, N'KT001', N'Kinh tế học vi mô', N'Trần Thị C', N'Kinh tế', 3, 110000, 12),
    (7, N'TN001', N'Truyện cổ tích Việt Nam', N'Nhiều tác giả', N'Kim Đồng', 4, 48000, 0);
SET IDENTITY_INSERT dbo.Sach OFF;

SET IDENTITY_INSERT dbo.PhieuNhap ON;
INSERT INTO dbo.PhieuNhap ([MaPhieuNhap], [MaNhaCungCap], [MaNguoiDung], [NgayTao], [TongTien]) VALUES
    (1, 1, 2, N'2026-10-05 09:00:00', 4070000),
    (2, 2, 2, N'2026-11-02 14:30:00', 1000000);
SET IDENTITY_INSERT dbo.PhieuNhap OFF;

INSERT INTO dbo.ChiTietPhieuNhap ([MaPhieuNhap], [MaSachId], [SoLuong], [DonGiaNhap]) VALUES
    (1, 1, 40, 38000),
    (1, 4, 30, 85000),
    (2, 2, 20, 50000);

SET IDENTITY_INSERT dbo.HoaDon ON;
INSERT INTO dbo.HoaDon ([MaHoaDon], [MaNguoiDung], [TenKhachHang], [NgayTao], [TongTien], [PhuongThucThanhToan], [TienKhachDua], [TienThua]) VALUES
    (1, 3, N'Lê Minh', N'2026-10-12 10:15:00', 230000, N'CASH', 250000, 20000),
    (2, 3, N'Khách lẻ', N'2026-11-08 16:40:00', 216000, N'TRANSFER', 216000, 0),
    (3, 3, N'Hoàng Anh', N'2026-11-20 11:05:00', 370000, N'CARD', 370000, 0);
SET IDENTITY_INSERT dbo.HoaDon OFF;

INSERT INTO dbo.ChiTietHoaDon ([MaHoaDon], [MaSachId], [SoLuong], [DonGiaBan]) VALUES
    (1, 1, 2, 55000),
    (1, 4, 1, 120000),
    (2, 2, 3, 72000),
    (3, 1, 5, 55000),
    (3, 5, 1, 95000);
GO

-- ============ VIEW / THỦ TỤC BÁO CÁO ============
CREATE VIEW dbo.vw_Inventory AS
    SELECT b.[MaSach] AS Code, b.[TenSach] AS Title, c.[TenTheLoai] AS CategoryName,
           b.[SoLuongTon] AS Quantity, b.[GiaBan] AS SalePrice,
           b.[SoLuongTon] * b.[GiaBan] AS StockValue
    FROM dbo.Sach b JOIN dbo.TheLoai c ON c.[MaTheLoai] = b.[MaTheLoai]
    WHERE b.[DangKinhDoanh] = 1;
GO

CREATE PROCEDURE dbo.sp_RevenueByDay @From DATE, @To DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST([NgayTao] AS DATE) AS SaleDate, COUNT(*) AS InvoiceCount, SUM([TongTien]) AS Revenue
    FROM dbo.HoaDon
    WHERE [NgayTao] >= @From AND [NgayTao] < DATEADD(DAY, 1, @To)
    GROUP BY CAST([NgayTao] AS DATE)
    ORDER BY SaleDate;
END
GO

CREATE PROCEDURE dbo.sp_BestSellers @From DATE, @To DATE, @Top INT = 10 AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top) b.[MaSach] AS Code, b.[TenSach] AS Title, SUM(d.[SoLuong]) AS SoldQuantity,
           SUM(d.[SoLuong] * d.[DonGiaBan]) AS Revenue
    FROM dbo.ChiTietHoaDon d
    JOIN dbo.HoaDon i ON i.[MaHoaDon] = d.[MaHoaDon]
    JOIN dbo.Sach b ON b.[MaSachId] = d.[MaSachId]
    WHERE i.[NgayTao] >= @From AND i.[NgayTao] < DATEADD(DAY, 1, @To)
    GROUP BY b.[MaSach], b.[TenSach]
    ORDER BY SoldQuantity DESC, Revenue DESC, b.[MaSach];
END
GO
