USE BookStoreDB;
GO
SET XACT_ABORT ON;
BEGIN TRY
	BEGIN TRANSACTION;

	IF OBJECT_ID(N'dbo.vw_Inventory', N'V') IS NOT NULL DROP VIEW dbo.vw_Inventory;
	IF OBJECT_ID(N'dbo.sp_RevenueByDay', N'P') IS NOT NULL DROP PROCEDURE dbo.sp_RevenueByDay;
	IF OBJECT_ID(N'dbo.sp_BestSellers', N'P') IS NOT NULL DROP PROCEDURE dbo.sp_BestSellers;

	DECLARE @table SYSNAME, @constraint SYSNAME, @sql NVARCHAR(MAX);
	DECLARE check_constraints CURSOR LOCAL FAST_FORWARD FOR
		SELECT OBJECT_NAME(parent_object_id), name
		FROM sys.check_constraints
		WHERE parent_object_id IN (
			OBJECT_ID(N'dbo.Books'), OBJECT_ID(N'dbo.ImportReceipts'),
			OBJECT_ID(N'dbo.ImportDetails'), OBJECT_ID(N'dbo.Invoices'),
			OBJECT_ID(N'dbo.InvoiceDetails')
		);
	OPEN check_constraints;
	FETCH NEXT FROM check_constraints INTO @table, @constraint;
	WHILE @@FETCH_STATUS = 0
	BEGIN
		SET @sql = N'ALTER TABLE dbo.' + QUOTENAME(@table) + N' DROP CONSTRAINT ' + QUOTENAME(@constraint) + N';';
		EXEC sys.sp_executesql @sql;
		FETCH NEXT FROM check_constraints INTO @table, @constraint;
	END;
	CLOSE check_constraints;
	DEALLOCATE check_constraints;

	IF COL_LENGTH(N'dbo.Roles', N'MãVaiTrò') IS NOT NULL EXEC sys.sp_rename N'dbo.Roles.[MãVaiTrò]', N'MaVaiTro', N'COLUMN';
	IF COL_LENGTH(N'dbo.Roles', N'TênVaiTrò') IS NOT NULL EXEC sys.sp_rename N'dbo.Roles.[TênVaiTrò]', N'TenVaiTro', N'COLUMN';
	IF COL_LENGTH(N'dbo.Users', N'MãNgườiDùng') IS NOT NULL EXEC sys.sp_rename N'dbo.Users.[MãNgườiDùng]', N'MaNguoiDung', N'COLUMN';
	IF COL_LENGTH(N'dbo.Users', N'TênĐăngNhập') IS NOT NULL EXEC sys.sp_rename N'dbo.Users.[TênĐăngNhập]', N'TenDangNhap', N'COLUMN';
	IF COL_LENGTH(N'dbo.Users', N'MậtKhẩuBăm') IS NOT NULL EXEC sys.sp_rename N'dbo.Users.[MậtKhẩuBăm]', N'MatKhauBam', N'COLUMN';
	IF COL_LENGTH(N'dbo.Users', N'HọTên') IS NOT NULL EXEC sys.sp_rename N'dbo.Users.[HọTên]', N'HoTen', N'COLUMN';
	IF COL_LENGTH(N'dbo.Users', N'MãVaiTrò') IS NOT NULL EXEC sys.sp_rename N'dbo.Users.[MãVaiTrò]', N'MaVaiTro', N'COLUMN';
	IF COL_LENGTH(N'dbo.Users', N'ĐangHoạtĐộng') IS NOT NULL EXEC sys.sp_rename N'dbo.Users.[ĐangHoạtĐộng]', N'DangHoatDong', N'COLUMN';
	IF COL_LENGTH(N'dbo.Categories', N'MãThểLoại') IS NOT NULL EXEC sys.sp_rename N'dbo.Categories.[MãThểLoại]', N'MaTheLoai', N'COLUMN';
	IF COL_LENGTH(N'dbo.Categories', N'TênThểLoại') IS NOT NULL EXEC sys.sp_rename N'dbo.Categories.[TênThểLoại]', N'TenTheLoai', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'MãSáchID') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[MãSáchID]', N'MaSachId', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'MãSách') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[MãSách]', N'MaSach', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'TênSách') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[TênSách]', N'TenSach', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'TácGiả') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[TácGiả]', N'TacGia', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'NhàXuấtBản') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[NhàXuấtBản]', N'NhaXuatBan', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'MãThểLoại') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[MãThểLoại]', N'MaTheLoai', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'GiáBán') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[GiáBán]', N'GiaBan', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'SốLượngTồn') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[SốLượngTồn]', N'SoLuongTon', N'COLUMN';
	IF COL_LENGTH(N'dbo.Books', N'ĐangKinhDoanh') IS NOT NULL EXEC sys.sp_rename N'dbo.Books.[ĐangKinhDoanh]', N'DangKinhDoanh', N'COLUMN';
	IF COL_LENGTH(N'dbo.PriceHistory', N'MãLịchSửGiá') IS NOT NULL EXEC sys.sp_rename N'dbo.PriceHistory.[MãLịchSửGiá]', N'MaLichSuGia', N'COLUMN';
	IF COL_LENGTH(N'dbo.PriceHistory', N'MãSáchID') IS NOT NULL EXEC sys.sp_rename N'dbo.PriceHistory.[MãSáchID]', N'MaSachId', N'COLUMN';
	IF COL_LENGTH(N'dbo.PriceHistory', N'GiáCũ') IS NOT NULL EXEC sys.sp_rename N'dbo.PriceHistory.[GiáCũ]', N'GiaCu', N'COLUMN';
	IF COL_LENGTH(N'dbo.PriceHistory', N'GiáMới') IS NOT NULL EXEC sys.sp_rename N'dbo.PriceHistory.[GiáMới]', N'GiaMoi', N'COLUMN';
	IF COL_LENGTH(N'dbo.PriceHistory', N'ThờiGianThayĐổi') IS NOT NULL EXEC sys.sp_rename N'dbo.PriceHistory.[ThờiGianThayĐổi]', N'ThoiGianThayDoi', N'COLUMN';
	IF COL_LENGTH(N'dbo.PriceHistory', N'MãNgườiDùng') IS NOT NULL EXEC sys.sp_rename N'dbo.PriceHistory.[MãNgườiDùng]', N'MaNguoiDung', N'COLUMN';
	IF COL_LENGTH(N'dbo.Suppliers', N'MãNhàCungCấp') IS NOT NULL EXEC sys.sp_rename N'dbo.Suppliers.[MãNhàCungCấp]', N'MaNhaCungCap', N'COLUMN';
	IF COL_LENGTH(N'dbo.Suppliers', N'TênNhàCungCấp') IS NOT NULL EXEC sys.sp_rename N'dbo.Suppliers.[TênNhàCungCấp]', N'TenNhaCungCap', N'COLUMN';
	IF COL_LENGTH(N'dbo.Suppliers', N'SốĐiệnThoại') IS NOT NULL EXEC sys.sp_rename N'dbo.Suppliers.[SốĐiệnThoại]', N'SoDienThoai', N'COLUMN';
	IF COL_LENGTH(N'dbo.Suppliers', N'ĐịaChỉ') IS NOT NULL EXEC sys.sp_rename N'dbo.Suppliers.[ĐịaChỉ]', N'DiaChi', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportReceipts', N'MãPhiếuNhập') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportReceipts.[MãPhiếuNhập]', N'MaPhieuNhap', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportReceipts', N'MãNhàCungCấp') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportReceipts.[MãNhàCungCấp]', N'MaNhaCungCap', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportReceipts', N'MãNgườiDùng') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportReceipts.[MãNgườiDùng]', N'MaNguoiDung', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportReceipts', N'NgàyTạo') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportReceipts.[NgàyTạo]', N'NgayTao', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportReceipts', N'TổngTiền') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportReceipts.[TổngTiền]', N'TongTien', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportDetails', N'MãPhiếuNhập') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportDetails.[MãPhiếuNhập]', N'MaPhieuNhap', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportDetails', N'MãSáchID') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportDetails.[MãSáchID]', N'MaSachId', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportDetails', N'SốLượng') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportDetails.[SốLượng]', N'SoLuong', N'COLUMN';
	IF COL_LENGTH(N'dbo.ImportDetails', N'ĐơnGiáNhập') IS NOT NULL EXEC sys.sp_rename N'dbo.ImportDetails.[ĐơnGiáNhập]', N'DonGiaNhap', N'COLUMN';
	IF COL_LENGTH(N'dbo.Invoices', N'MãHóaĐơn') IS NOT NULL EXEC sys.sp_rename N'dbo.Invoices.[MãHóaĐơn]', N'MaHoaDon', N'COLUMN';
	IF COL_LENGTH(N'dbo.Invoices', N'MãNgườiDùng') IS NOT NULL EXEC sys.sp_rename N'dbo.Invoices.[MãNgườiDùng]', N'MaNguoiDung', N'COLUMN';
	IF COL_LENGTH(N'dbo.Invoices', N'TênKháchHàng') IS NOT NULL EXEC sys.sp_rename N'dbo.Invoices.[TênKháchHàng]', N'TenKhachHang', N'COLUMN';
	IF COL_LENGTH(N'dbo.Invoices', N'NgàyTạo') IS NOT NULL EXEC sys.sp_rename N'dbo.Invoices.[NgàyTạo]', N'NgayTao', N'COLUMN';
	IF COL_LENGTH(N'dbo.Invoices', N'TổngTiền') IS NOT NULL EXEC sys.sp_rename N'dbo.Invoices.[TổngTiền]', N'TongTien', N'COLUMN';
	IF COL_LENGTH(N'dbo.Invoices', N'PhươngThứcThanhToán') IS NOT NULL EXEC sys.sp_rename N'dbo.Invoices.[PhươngThứcThanhToán]', N'PhuongThucThanhToan', N'COLUMN';
	IF COL_LENGTH(N'dbo.Invoices', N'TiềnKháchĐưa') IS NOT NULL EXEC sys.sp_rename N'dbo.Invoices.[TiềnKháchĐưa]', N'TienKhachDua', N'COLUMN';
	IF COL_LENGTH(N'dbo.Invoices', N'TiềnThừa') IS NOT NULL EXEC sys.sp_rename N'dbo.Invoices.[TiềnThừa]', N'TienThua', N'COLUMN';
	IF COL_LENGTH(N'dbo.InvoiceDetails', N'MãHóaĐơn') IS NOT NULL EXEC sys.sp_rename N'dbo.InvoiceDetails.[MãHóaĐơn]', N'MaHoaDon', N'COLUMN';
	IF COL_LENGTH(N'dbo.InvoiceDetails', N'MãSáchID') IS NOT NULL EXEC sys.sp_rename N'dbo.InvoiceDetails.[MãSáchID]', N'MaSachId', N'COLUMN';
	IF COL_LENGTH(N'dbo.InvoiceDetails', N'SốLượng') IS NOT NULL EXEC sys.sp_rename N'dbo.InvoiceDetails.[SốLượng]', N'SoLuong', N'COLUMN';
	IF COL_LENGTH(N'dbo.InvoiceDetails', N'ĐơnGiáBán') IS NOT NULL EXEC sys.sp_rename N'dbo.InvoiceDetails.[ĐơnGiáBán]', N'DonGiaBan', N'COLUMN';

	IF OBJECT_ID(N'dbo.Roles', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.VaiTro', N'U') IS NULL EXEC sys.sp_rename N'dbo.Roles', N'VaiTro', N'OBJECT';
	IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.NguoiDung', N'U') IS NULL EXEC sys.sp_rename N'dbo.Users', N'NguoiDung', N'OBJECT';
	IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.TheLoai', N'U') IS NULL EXEC sys.sp_rename N'dbo.Categories', N'TheLoai', N'OBJECT';
	IF OBJECT_ID(N'dbo.Books', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.Sach', N'U') IS NULL EXEC sys.sp_rename N'dbo.Books', N'Sach', N'OBJECT';
	IF OBJECT_ID(N'dbo.PriceHistory', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.LichSuGia', N'U') IS NULL EXEC sys.sp_rename N'dbo.PriceHistory', N'LichSuGia', N'OBJECT';
	IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.NhaCungCap', N'U') IS NULL EXEC sys.sp_rename N'dbo.Suppliers', N'NhaCungCap', N'OBJECT';
	IF OBJECT_ID(N'dbo.ImportReceipts', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.PhieuNhap', N'U') IS NULL EXEC sys.sp_rename N'dbo.ImportReceipts', N'PhieuNhap', N'OBJECT';
	IF OBJECT_ID(N'dbo.ImportDetails', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.ChiTietPhieuNhap', N'U') IS NULL EXEC sys.sp_rename N'dbo.ImportDetails', N'ChiTietPhieuNhap', N'OBJECT';
	IF OBJECT_ID(N'dbo.Invoices', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL EXEC sys.sp_rename N'dbo.Invoices', N'HoaDon', N'OBJECT';
	IF OBJECT_ID(N'dbo.InvoiceDetails', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NULL EXEC sys.sp_rename N'dbo.InvoiceDetails', N'ChiTietHoaDon', N'OBJECT';

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Sach_GiaBan') EXEC sys.sp_executesql N'ALTER TABLE dbo.Sach ADD CONSTRAINT CK_Sach_GiaBan CHECK ([GiaBan] >= 0);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Sach_SoLuongTon') EXEC sys.sp_executesql N'ALTER TABLE dbo.Sach ADD CONSTRAINT CK_Sach_SoLuongTon CHECK ([SoLuongTon] >= 0);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PhieuNhap_TongTien') EXEC sys.sp_executesql N'ALTER TABLE dbo.PhieuNhap ADD CONSTRAINT CK_PhieuNhap_TongTien CHECK ([TongTien] >= 0);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_ChiTietPhieuNhap_SoLuong') EXEC sys.sp_executesql N'ALTER TABLE dbo.ChiTietPhieuNhap ADD CONSTRAINT CK_ChiTietPhieuNhap_SoLuong CHECK ([SoLuong] > 0);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_ChiTietPhieuNhap_DonGia') EXEC sys.sp_executesql N'ALTER TABLE dbo.ChiTietPhieuNhap ADD CONSTRAINT CK_ChiTietPhieuNhap_DonGia CHECK ([DonGiaNhap] >= 0);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HoaDon_TongTien') EXEC sys.sp_executesql N'ALTER TABLE dbo.HoaDon ADD CONSTRAINT CK_HoaDon_TongTien CHECK ([TongTien] >= 0);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HoaDon_PhuongThuc') EXEC sys.sp_executesql N'ALTER TABLE dbo.HoaDon ADD CONSTRAINT CK_HoaDon_PhuongThuc CHECK ([PhuongThucThanhToan] IN (''CASH'',''TRANSFER'',''CARD''));';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HoaDon_TienThua') EXEC sys.sp_executesql N'ALTER TABLE dbo.HoaDon ADD CONSTRAINT CK_HoaDon_TienThua CHECK ([TienThua] >= 0);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HoaDon_ThanhToan') EXEC sys.sp_executesql N'ALTER TABLE dbo.HoaDon ADD CONSTRAINT CK_HoaDon_ThanhToan CHECK ([TienKhachDua] - [TienThua] = [TongTien]);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_ChiTietHoaDon_SoLuong') EXEC sys.sp_executesql N'ALTER TABLE dbo.ChiTietHoaDon ADD CONSTRAINT CK_ChiTietHoaDon_SoLuong CHECK ([SoLuong] > 0);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_ChiTietHoaDon_DonGia') EXEC sys.sp_executesql N'ALTER TABLE dbo.ChiTietHoaDon ADD CONSTRAINT CK_ChiTietHoaDon_DonGia CHECK ([DonGiaBan] >= 0);';

	EXEC sys.sp_executesql N'CREATE VIEW dbo.vw_Inventory AS
		SELECT b.[MaSach] AS Code, b.[TenSach] AS Title, c.[TenTheLoai] AS CategoryName,
			   b.[SoLuongTon] AS Quantity, b.[GiaBan] AS SalePrice,
			   b.[SoLuongTon] * b.[GiaBan] AS StockValue
		FROM dbo.Sach b JOIN dbo.TheLoai c ON c.[MaTheLoai] = b.[MaTheLoai]
		WHERE b.[DangKinhDoanh] = 1;';

	EXEC sys.sp_executesql N'CREATE PROCEDURE dbo.sp_RevenueByDay @From DATE, @To DATE AS
	BEGIN
		SET NOCOUNT ON;
		SELECT CAST([NgayTao] AS DATE) AS SaleDate, COUNT(*) AS InvoiceCount, SUM([TongTien]) AS Revenue
		FROM dbo.HoaDon
		WHERE [NgayTao] >= @From AND [NgayTao] < DATEADD(DAY, 1, @To)
		GROUP BY CAST([NgayTao] AS DATE)
		ORDER BY SaleDate;
	END';

	EXEC sys.sp_executesql N'CREATE PROCEDURE dbo.sp_BestSellers @From DATE, @To DATE, @Top INT = 10 AS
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
	END';

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF CURSOR_STATUS('local', 'check_constraints') >= 0 CLOSE check_constraints;
	IF CURSOR_STATUS('local', 'check_constraints') > -3 DEALLOCATE check_constraints;
	IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
	THROW;
END CATCH;
GO
