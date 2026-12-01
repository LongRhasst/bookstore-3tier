using System;
using System.Collections.Generic;
using BookStore.DTO;

namespace BookStore.DAL
{
    public abstract class Repository
    {
        protected readonly Database Database;
        protected Repository(Database database) { Database = database; }

        protected List<T> Query<T>(string sql, Func<Row, T> map, params object[] args)
        {
            using (var db = Database.Open()) return db.Query(sql, map, args);
        }

        protected int Execute(string sql, params object[] args)
        {
            using (var db = Database.Open()) return db.Execute(sql, args);
        }

        protected int Insert(string sql, params object[] args)
        {
            using (var db = Database.Open()) return db.Insert(sql, args);
        }

        protected long Scalar(string sql, params object[] args)
        {
            using (var db = Database.Open()) return db.Scalar(sql, args);
        }
    }

    public class UserDal : Repository
    {
        public UserDal(Database database) : base(database) { }

        private static User Map(Row r)
        {
            return new User
            {
                UserId = r.Int("UserId"), Username = r.Text("Username"), PasswordHash = r.Text("PasswordHash"),
                FullName = r.Text("FullName"), Role = (Role)r.Int("RoleId"), IsActive = r.Int("IsActive") == 1
            };
        }

        public User FindByUsername(string username)
        {
            var list = Query("SELECT [MaNguoiDung] AS UserId, [TenDangNhap] AS Username, [MatKhauBam] AS PasswordHash, [HoTen] AS FullName, [MaVaiTro] AS RoleId, [DangHoatDong] AS IsActive FROM NguoiDung WHERE [TenDangNhap] = ?", Map, username);
            return list.Count == 0 ? null : list[0];
        }

        public User Find(int userId)
        {
            var list = Query("SELECT [MaNguoiDung] AS UserId, [TenDangNhap] AS Username, [MatKhauBam] AS PasswordHash, [HoTen] AS FullName, [MaVaiTro] AS RoleId, [DangHoatDong] AS IsActive FROM NguoiDung WHERE [MaNguoiDung] = ?", Map, userId);
            return list.Count == 0 ? null : list[0];
        }

        public List<User> GetAll() { return Query("SELECT [MaNguoiDung] AS UserId, [TenDangNhap] AS Username, [MatKhauBam] AS PasswordHash, [HoTen] AS FullName, [MaVaiTro] AS RoleId, [DangHoatDong] AS IsActive FROM NguoiDung ORDER BY [TenDangNhap]", Map); }

        public int Add(User u)
        {
            return Insert("INSERT INTO NguoiDung([TenDangNhap], [MatKhauBam], [HoTen], [MaVaiTro], [DangHoatDong]) VALUES(?,?,?,?,?)",
                u.Username, u.PasswordHash, u.FullName, u.Role, u.IsActive);
        }

        public void Update(User u)
        {
            Execute("UPDATE NguoiDung SET [HoTen] = ?, [MaVaiTro] = ?, [DangHoatDong] = ? WHERE [MaNguoiDung] = ?",
                u.FullName, u.Role, u.IsActive, u.UserId);
        }

        public void SetPassword(int userId, string hash)
        {
            Execute("UPDATE NguoiDung SET [MatKhauBam] = ? WHERE [MaNguoiDung] = ?", hash, userId);
        }
    }

    public class CategoryDal : Repository
    {
        public CategoryDal(Database database) : base(database) { }

        public List<Category> GetAll()
        {
            return Query("SELECT [MaTheLoai] AS CategoryId, [TenTheLoai] AS Name FROM TheLoai ORDER BY [TenTheLoai]",
                delegate(Row r) { return new Category { CategoryId = r.Int("CategoryId"), Name = r.Text("Name") }; });
        }

        public int Add(string name) { return Insert("INSERT INTO TheLoai([TenTheLoai]) VALUES(?)", name); }

        public void Update(int oldId, int newId, string name)
        {
            using (var db = Database.Open())
            {
                db.InTransaction(delegate
                {
                    if (db.Scalar("SELECT COUNT(*) AS v FROM TheLoai WHERE [MaTheLoai] = ?", oldId) == 0)
                        throw new DataException(0, "Không tìm thấy thể loại.");

                    if (oldId == newId)
                    {
                        db.Execute("UPDATE TheLoai SET [TenTheLoai] = ? WHERE [MaTheLoai] = ?", name, oldId);
                        return;
                    }

                    db.Execute("SET IDENTITY_INSERT dbo.TheLoai ON");
                    try
                    {
                        db.Execute("INSERT INTO dbo.TheLoai([MaTheLoai], [TenTheLoai]) VALUES(?, ?)", newId, name);
                        db.Execute("UPDATE dbo.Sach SET [MaTheLoai] = ? WHERE [MaTheLoai] = ?", newId, oldId);
                        db.Execute("DELETE FROM dbo.TheLoai WHERE [MaTheLoai] = ?", oldId);
                    }
                    finally { db.Execute("SET IDENTITY_INSERT dbo.TheLoai OFF"); }
                });
            }
        }

        public void Delete(int id) { Execute("DELETE FROM TheLoai WHERE [MaTheLoai] = ?", id); }

        public bool HasBooks(int id)
        {
            return Scalar("SELECT COUNT(*) AS v FROM Sach WHERE [MaTheLoai] = ?", id) > 0;
        }
    }

    public class BookDal : Repository
    {
        public BookDal(Database database) : base(database) { }

        private static Book Map(Row r)
        {
            return new Book
            {
                BookId = r.Int("BookId"), Code = r.Text("Code"), Title = r.Text("Title"), Author = r.Text("Author"),
                Publisher = r.Text("Publisher"), CategoryId = r.Int("CategoryId"), CategoryName = r.Text("CategoryName"),
                SalePrice = r.Long("SalePrice"), Quantity = r.Int("Quantity")
            };
        }

        private const string Select =
            "SELECT b.[MaSachId] AS BookId, b.[MaSach] AS Code, b.[TenSach] AS Title, b.[TacGia] AS Author, b.[NhaXuatBan] AS Publisher, " +
            "b.[MaTheLoai] AS CategoryId, c.[TenTheLoai] AS CategoryName, b.[GiaBan] AS SalePrice, b.[SoLuongTon] AS Quantity " +
            "FROM Sach b JOIN TheLoai c ON c.[MaTheLoai] = b.[MaTheLoai] WHERE b.[DangKinhDoanh] = 1";

        /// <summary>Lấy sách đang kinh doanh, có thể lọc theo thể loại (0 = tất cả) và từ khóa.</summary>
        public List<Book> Search(string keyword, int categoryId)
        {
            var all = Query(Select + " AND (? = 0 OR b.[MaTheLoai] = ?) ORDER BY b.[MaSach]", Map, categoryId, categoryId);
            if (string.IsNullOrWhiteSpace(keyword)) return all;
            // Lọc trong C# để tìm kiếm không phân biệt hoa/thường với chữ có dấu.
            string k = keyword.Trim();
            return all.FindAll(delegate(Book b)
            {
                return Contains(b.Code, k) || Contains(b.Title, k) || Contains(b.Author, k);
            });
        }

        private static bool Contains(string text, string keyword)
        {
            return text.IndexOf(keyword, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        public Book Find(int bookId)
        {
            var list = Query(Select + " AND b.[MaSachId] = ?", Map, bookId);
            return list.Count == 0 ? null : list[0];
        }

        public int Add(Book b)
        {
            // Số lượng luôn bắt đầu từ 0, chỉ tăng qua phiếu nhập
            return Insert("INSERT INTO Sach([MaSach], [TenSach], [TacGia], [NhaXuatBan], [MaTheLoai], [GiaBan]) VALUES(?,?,?,?,?,?)",
                b.Code, b.Title, b.Author, b.Publisher, b.CategoryId, b.SalePrice);
        }

        /// <summary>Cập nhật thông tin mô tả (không đụng tới giá và số lượng).</summary>
        public void Update(Book b)
        {
            Execute("UPDATE Sach SET [MaSach] = ?, [TenSach] = ?, [TacGia] = ?, [NhaXuatBan] = ?, [MaTheLoai] = ? WHERE [MaSachId] = ?",
                b.Code, b.Title, b.Author, b.Publisher, b.CategoryId, b.BookId);
        }

        public void ChangePrice(int bookId, long newPrice, int userId, DateTime at)
        {
            using (var db = Database.Open())
            {
                db.InTransaction(delegate
                {
                    long old = db.Scalar("SELECT [GiaBan] AS v FROM Sach WHERE [MaSachId] = ?", bookId);
                    if (old == newPrice) return;
                    db.Execute("UPDATE Sach SET [GiaBan] = ? WHERE [MaSachId] = ?", newPrice, bookId);
                    db.Execute("INSERT INTO LichSuGia([MaSachId], [GiaCu], [GiaMoi], [ThoiGianThayDoi], [MaNguoiDung]) VALUES(?,?,?,?,?)",
                        bookId, old, newPrice, at, userId);
                });
            }
        }

        /// <summary>Xóa hẳn nếu chưa phát sinh giao dịch; ngược lại chỉ ngừng kinh doanh để giữ lịch sử.</summary>
        public void Delete(int bookId)
        {
            using (var db = Database.Open())
            {
                db.InTransaction(delegate
                {
                    long used = db.Scalar(
                        "SELECT (SELECT COUNT(*) FROM ChiTietHoaDon WHERE [MaSachId] = ?) + " +
                        "(SELECT COUNT(*) FROM ChiTietPhieuNhap WHERE [MaSachId] = ?) AS v", bookId, bookId);
                    db.Execute(used > 0 ? "UPDATE Sach SET [DangKinhDoanh] = 0 WHERE [MaSachId] = ?"
                                        : "DELETE FROM Sach WHERE [MaSachId] = ?", bookId);
                });
            }
        }
    }

    public class SupplierDal : Repository
    {
        public SupplierDal(Database database) : base(database) { }

        public List<Supplier> GetAll()
        {
            return Query("SELECT [MaNhaCungCap] AS SupplierId, [TenNhaCungCap] AS Name, [SoDienThoai] AS Phone, [DiaChi] AS Address FROM NhaCungCap ORDER BY [TenNhaCungCap]", delegate(Row r)
            {
                return new Supplier
                {
                    SupplierId = r.Int("SupplierId"), Name = r.Text("Name"),
                    Phone = r.Text("Phone"), Address = r.Text("Address")
                };
            });
        }

        public int Add(Supplier s)
        {
            return Insert("INSERT INTO NhaCungCap([TenNhaCungCap], [SoDienThoai], [DiaChi]) VALUES(?,?,?)", s.Name, s.Phone, s.Address);
        }
    }

    public class ImportDal : Repository
    {
        public ImportDal(Database database) : base(database) { }

        /// <summary>Lưu phiếu nhập và cộng tồn kho trong cùng một giao dịch.</summary>
        public int Create(ImportReceipt receipt)
        {
            int id = 0;
            using (var db = Database.Open())
            {
                db.InTransaction(delegate
                {
                    id = db.Insert("INSERT INTO PhieuNhap([MaNhaCungCap], [MaNguoiDung], [NgayTao], [TongTien]) VALUES(?,?,?,?)",
                        receipt.SupplierId, receipt.UserId, receipt.CreatedAt, receipt.TotalAmount);
                    foreach (var line in receipt.Lines)
                    {
                        if (db.Execute("UPDATE Sach SET [SoLuongTon] = [SoLuongTon] + ? WHERE [MaSachId] = ? AND [DangKinhDoanh] = 1",
                                line.Quantity, line.BookId) != 1)
                            throw new DataException(0, "Sách không tồn tại hoặc đã ngừng kinh doanh.");
                        db.Execute("INSERT INTO ChiTietPhieuNhap([MaPhieuNhap], [MaSachId], [SoLuong], [DonGiaNhap]) VALUES(?,?,?,?)",
                            id, line.BookId, line.Quantity, line.UnitPrice);
                    }
                });
            }
            return id;
        }

        public List<ImportReceipt> GetAll()
        {
            return Query(
                "SELECT r.[MaPhieuNhap] AS ReceiptId, r.[MaNhaCungCap] AS SupplierId, s.[TenNhaCungCap] AS SupplierName, " +
                "r.[MaNguoiDung] AS UserId, u.[HoTen] AS UserName, r.[NgayTao] AS CreatedAt, r.[TongTien] AS TotalAmount " +
                "FROM PhieuNhap r JOIN NhaCungCap s ON s.[MaNhaCungCap] = r.[MaNhaCungCap] " +
                "JOIN NguoiDung u ON u.[MaNguoiDung] = r.[MaNguoiDung] ORDER BY r.[MaPhieuNhap] DESC",
                delegate(Row r)
                {
                    return new ImportReceipt
                    {
                        ReceiptId = r.Int("ReceiptId"), SupplierId = r.Int("SupplierId"),
                        SupplierName = r.Text("SupplierName"), UserId = r.Int("UserId"), UserName = r.Text("UserName"),
                        CreatedAt = r.Date("CreatedAt"), TotalAmount = r.Long("TotalAmount")
                    };
                });
        }

        public List<LineItem> GetLines(int receiptId)
        {
            return Query(
                "SELECT d.[MaSachId] AS BookId, b.[TenSach] AS Title, d.[SoLuong] AS Quantity, d.[DonGiaNhap] AS Price " +
                "FROM ChiTietPhieuNhap d JOIN Sach b ON b.[MaSachId] = d.[MaSachId] " +
                "WHERE d.[MaPhieuNhap] = ? ORDER BY b.[TenSach]",
                LineMapper.Map, receiptId);
        }
    }

    internal static class LineMapper
    {
        public static LineItem Map(Row r)
        {
            return new LineItem
            {
                BookId = r.Int("BookId"), BookTitle = r.Text("Title"),
                Quantity = r.Int("Quantity"), UnitPrice = r.Long("Price")
            };
        }
    }

    public class InvoiceDal : Repository
    {
        public InvoiceDal(Database database) : base(database) { }

        /// <summary>Lưu hóa đơn và trừ tồn kho; hết hàng ở bất kỳ dòng nào thì hủy cả hóa đơn.</summary>
        public int Create(Invoice invoice)
        {
            int id = 0;
            using (var db = Database.Open())
            {
                db.InTransaction(delegate
                {
                    id = db.Insert(
                        "INSERT INTO HoaDon([MaNguoiDung], [TenKhachHang], [NgayTao], [TongTien], [PhuongThucThanhToan], [TienKhachDua], [TienThua]) " +
                        "VALUES(?,?,?,?,?,?,?)",
                        invoice.UserId, invoice.CustomerName, invoice.CreatedAt, invoice.TotalAmount,
                        invoice.PaymentMethod, invoice.AmountPaid, invoice.ChangeAmount);
                    foreach (var line in invoice.Lines)
                    {
                        if (db.Execute(
                                "UPDATE Sach SET [SoLuongTon] = [SoLuongTon] - ? WHERE [MaSachId] = ? AND [DangKinhDoanh] = 1 AND [SoLuongTon] >= ? AND [GiaBan] = ?",
                                line.Quantity, line.BookId, line.Quantity, line.UnitPrice) != 1)
                            throw new DataException(0,
                                "Không đủ tồn kho hoặc giá vừa thay đổi: " + line.BookTitle + ". Hãy tải lại danh sách sách.");
                        db.Execute("INSERT INTO ChiTietHoaDon([MaHoaDon], [MaSachId], [SoLuong], [DonGiaBan]) VALUES(?,?,?,?)",
                            id, line.BookId, line.Quantity, line.UnitPrice);
                    }
                });
            }
            return id;
        }

        private static Invoice Map(Row r)
        {
            return new Invoice
            {
                InvoiceId = r.Int("InvoiceId"), UserId = r.Int("UserId"), UserName = r.Text("UserName"),
                CustomerName = r.Text("CustomerName"), CreatedAt = r.Date("CreatedAt"),
                TotalAmount = r.Long("TotalAmount"), PaymentMethod = r.Text("PaymentMethod"),
                AmountPaid = r.Long("AmountPaid"), ChangeAmount = r.Long("ChangeAmount")
            };
        }

        private const string Select =
            "SELECT i.[MaHoaDon] AS InvoiceId, i.[MaNguoiDung] AS UserId, u.[HoTen] AS UserName, " +
            "i.[TenKhachHang] AS CustomerName, i.[NgayTao] AS CreatedAt, i.[TongTien] AS TotalAmount, " +
            "i.[PhuongThucThanhToan] AS PaymentMethod, i.[TienKhachDua] AS AmountPaid, i.[TienThua] AS ChangeAmount " +
            "FROM HoaDon i JOIN NguoiDung u ON u.[MaNguoiDung] = i.[MaNguoiDung]";

        public List<Invoice> GetAll() { return Query(Select + " ORDER BY i.[MaHoaDon] DESC", Map); }

        public Invoice Find(int invoiceId)
        {
            var list = Query(Select + " WHERE i.[MaHoaDon] = ?", Map, invoiceId);
            if (list.Count == 0) return null;
            list[0].Lines = Query(
                "SELECT d.[MaSachId] AS BookId, b.[TenSach] AS Title, d.[SoLuong] AS Quantity, d.[DonGiaBan] AS Price " +
                "FROM ChiTietHoaDon d JOIN Sach b ON b.[MaSachId] = d.[MaSachId] " +
                "WHERE d.[MaHoaDon] = ? ORDER BY b.[TenSach]",
                LineMapper.Map, invoiceId);
            return list[0];
        }
    }

    public class ReportDal : Repository
    {
        public ReportDal(Database database) : base(database) { }

        /// <summary>Doanh thu theo ngày hoặc theo tháng trong khoảng [from, toExclusive).</summary>
        public List<RevenueRow> Revenue(DateTime from, DateTime toExclusive, bool byMonth)
        {
            int length = byMonth ? 7 : 10;
            string period = "CONVERT(CHAR(" + length + "), [NgayTao], 23)";
            return Query(
                "SELECT " + period + " AS Period, COUNT(*) AS Cnt, SUM([TongTien]) AS Revenue " +
                "FROM HoaDon WHERE [NgayTao] >= ? AND [NgayTao] < ? GROUP BY " + period + " ORDER BY Period",
                delegate(Row r)
                {
                    return new RevenueRow { Period = r.Text("Period"), InvoiceCount = r.Int("Cnt"), Revenue = r.Long("Revenue") };
                }, from, toExclusive);
        }

        public List<StockRow> Stock(int maxQuantity)
        {
            return Query(
                "SELECT b.[MaSach] AS Code, b.[TenSach] AS Title, c.[TenTheLoai] AS CategoryName, b.[SoLuongTon] AS Quantity, " +
                "b.[GiaBan] AS SalePrice, b.[SoLuongTon] * b.[GiaBan] AS StockValue " +
                "FROM Sach b JOIN TheLoai c ON c.[MaTheLoai] = b.[MaTheLoai] " +
                "WHERE b.[DangKinhDoanh] = 1 AND b.[SoLuongTon] <= ? ORDER BY b.[SoLuongTon], b.[MaSach]",
                delegate(Row r)
                {
                    return new StockRow
                    {
                        Code = r.Text("Code"), Title = r.Text("Title"), CategoryName = r.Text("CategoryName"),
                        Quantity = r.Int("Quantity"), SalePrice = r.Long("SalePrice"), StockValue = r.Long("StockValue")
                    };
                }, maxQuantity);
        }

        public List<BestSellerRow> BestSellers(DateTime from, DateTime toExclusive, int top)
        {
            return Query(
                "SELECT TOP (?) b.[MaSach] AS Code, b.[TenSach] AS Title, SUM(d.[SoLuong]) AS Sold, SUM(d.[SoLuong] * d.[DonGiaBan]) AS Revenue " +
                "FROM ChiTietHoaDon d JOIN HoaDon i ON i.[MaHoaDon] = d.[MaHoaDon] JOIN Sach b ON b.[MaSachId] = d.[MaSachId] " +
                "WHERE i.[NgayTao] >= ? AND i.[NgayTao] < ? GROUP BY b.[MaSachId], b.[MaSach], b.[TenSach] " +
                "ORDER BY Sold DESC, Revenue DESC, b.[MaSach]",
                delegate(Row r)
                {
                    return new BestSellerRow
                    {
                        Code = r.Text("Code"), Title = r.Text("Title"),
                        SoldQuantity = r.Int("Sold"), Revenue = r.Long("Revenue")
                    };
                }, top, from, toExclusive);
        }
    }
}
