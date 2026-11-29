using System;
using System.Collections.Generic;
using System.Linq;
using BookStore.BLL;
using BookStore.DTO;

namespace BookStore.Tests
{
    /// <summary>Kiểm thử tầng BLL + DAL trên các CSDL SQL Server tạm.</summary>
    internal static class Tests
    {
        private static int passed, failed;
        private static string scriptPath;

        private static int Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            if (args.Length == 0) throw new ArgumentException("Thiếu đường dẫn BookStore_SQLServer.sql.");
            scriptPath = args[0];

            Run("Đăng nhập đúng/sai", Login);
            Run("Phân quyền theo vai trò", Permissions);
            Run("Quản lý người dùng", Users);
            Run("CRUD sách, giá, thể loại", Books);
            Run("Nhập kho cộng tồn", Import);
            Run("Bán hàng và thanh toán", Sales);
            Run("Hết hàng thì hủy cả hóa đơn", SaleRollback);
            Run("Báo cáo doanh thu, tồn kho, bán chạy", Reports);
            Run("Dữ liệu tiếng Việt và chuỗi chứa dấu nháy", Unicode);
            Run("Giới hạn độ dài dữ liệu", Lengths);

            Console.WriteLine();
            Console.WriteLine("Kết quả: {0} đạt, {1} lỗi", passed, failed);
            return failed == 0 ? 0 : 1;
        }

        /// <summary>Mỗi ca kiểm thử dùng một CSDL SQL Server mới, được xóa sau khi chạy.</summary>
        private static void Run(string name, Action<AppServices> test)
        {
            try
            {
                using (var database = SqlServerTestDatabase.Create(scriptPath))
                    test(AppServices.ForSqlServer(database.ConnectionString));
                passed++;
                Console.WriteLine("[ĐẠT] " + name);
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine("[LỖI] " + name + ": " + ex.Message);
            }
        }

        private static void Check(bool condition, string what)
        {
            if (!condition) throw new Exception("sai: " + what);
        }

        private static void Rejects(Action action, string what)
        {
            try { action(); }
            catch (BusinessException) { return; }
            throw new Exception("đáng lẽ phải bị từ chối: " + what);
        }

        private static Book BookByCode(AppServices app, string code)
        {
            return app.Books.Search("", 0).Single(b => b.Code == code);
        }

        private static LineItem Line(int bookId, int quantity, long price = 0)
        {
            return new LineItem { BookId = bookId, Quantity = quantity, UnitPrice = price };
        }

        private static void Login(AppServices app)
        {
            Check(app.Auth.Login("admin", "admin123").Role == Role.Admin, "admin");
            Check(app.Auth.Login("KHO", "kho123").Role == Role.Warehouse, "kho, không phân biệt hoa thường");
            Check(app.Auth.Login("banhang", "banhang123").Role == Role.Sales, "banhang");
            Rejects(() => app.Auth.Login("admin", "sai"), "sai mật khẩu");
            Rejects(() => app.Auth.Login("khongco", "admin123"), "sai tên");
            Rejects(() => app.Auth.Login("admin' --", "x"), "chèn SQL");
            app.Auth.Login("kho", "kho123");
            Rejects(() => app.Auth.ChangePassword("sai", "matkhaumoi"), "mật khẩu cũ sai");
            app.Auth.ChangePassword("kho123", "matkhaumoi");
            app.Auth.Login("kho", "matkhaumoi");
        }

        private static void Permissions(AppServices app)
        {
            Rejects(() => app.Books.Search("", 0), "chưa đăng nhập");

            app.Auth.Login("banhang", "banhang123");
            Rejects(() => app.Books.Delete(7), "bán hàng xóa sách");
            Rejects(() => app.Books.ChangePrice(1, 1), "bán hàng đổi giá");
            Rejects(() => app.Imports.CreateReceipt(1, new[] { Line(1, 1, 1) }), "bán hàng nhập kho");
            Rejects(() => app.Reports.Revenue(DateTime.Today, DateTime.Today, false), "bán hàng xem doanh thu");
            Rejects(() => app.Users.GetAll(), "bán hàng quản lý user");

            app.Auth.Login("kho", "kho123");
            Rejects(() => app.Sales.Checkout("", new[] { Line(1, 1) }, "CASH", 1000000), "kho bán hàng");
            Rejects(() => app.Users.GetAll(), "kho quản lý user");

            app.Auth.Logout();
            Rejects(() => app.Reports.Stock(100), "đã đăng xuất");
        }

        private static void Users(AppServices app)
        {
            app.Auth.Login("admin", "admin123");
            int id = app.Users.Add("nv1", "123456", "Nhân viên 1", Role.Sales);
            Rejects(() => app.Users.Add("NV1", "123456", "Trùng", Role.Sales), "trùng tên đăng nhập");
            Rejects(() => app.Users.Add("nv2", "123", "Ngắn", Role.Sales), "mật khẩu ngắn");
            Rejects(() => app.Users.Update(1, "Admin", Role.Sales, true, null), "tự hạ quyền");
            app.Users.Update(id, "Nhân viên 1", Role.Sales, false, null);
            Rejects(() => app.Auth.Login("nv1", "123456"), "tài khoản bị khóa");
        }

        private static void Books(AppServices app)
        {
            app.Auth.Login("kho", "kho123");
            int cat = app.Books.AddCategory("Ngoại ngữ");
            var book = new Book { Code = "nn001", Title = "Tiếng Anh", CategoryId = cat, SalePrice = 50000 };
            int id = app.Books.Add(book);
            Check(BookByCode(app, "NN001").Quantity == 0, "sách mới tồn 0, mã viết hoa");
            Rejects(() => app.Books.Add(new Book { Code = "NN001", Title = "x", CategoryId = cat }), "trùng mã");
            Rejects(() => app.Books.Add(new Book { Code = "A", Title = " ", CategoryId = cat }), "thiếu tên");
            Rejects(() => app.Books.DeleteCategory(cat), "thể loại còn sách");

            book.BookId = id;
            book.Title = "Tiếng Anh nâng cao";
            book.SalePrice = 1;
            app.Books.Update(book);
            Check(BookByCode(app, "NN001").Title == "Tiếng Anh nâng cao", "sửa tên");
            Check(BookByCode(app, "NN001").SalePrice == 50000, "sửa thông tin không đổi giá");
            app.Books.ChangePrice(id, 65000);
            Check(BookByCode(app, "NN001").SalePrice == 65000, "đổi giá");
            Rejects(() => app.Books.ChangePrice(id, -1), "giá âm");

            Check(app.Books.Search("TIẾNG ANH", 0).Count == 1, "tìm không phân biệt hoa thường có dấu");
            Check(app.Books.Search("", cat).Count == 1, "lọc theo thể loại");

            int oldCategoryId = cat;
            cat += 1000;
            app.Books.UpdateCategory(oldCategoryId, cat, "Ngoại ngữ mới");
            Check(app.Books.Categories().Any(c => c.CategoryId == cat && c.Name == "Ngoại ngữ mới"),
                "sửa mã và tên thể loại");
            Check(BookByCode(app, "NN001").CategoryId == cat, "sửa mã thể loại phải giữ liên kết sách");
            Check(app.Books.Search("", oldCategoryId).Count == 0 && app.Books.Search("", cat).Count == 1,
                "lọc theo mã thể loại mới");
            Rejects(() => app.Books.UpdateCategory(cat, 0, "Sai"), "mã thể loại không hợp lệ");

            app.Books.Delete(id);
            Check(app.Books.Search("", cat).Count == 0, "đã xóa");
            app.Books.DeleteCategory(cat);
            Rejects(() => app.Books.Delete(1), "còn tồn kho");

            // Sách đã phát sinh giao dịch vẫn xóa được khi hết tồn, lịch sử được giữ lại
            app.Auth.Login("admin", "admin123");
            var first = BookByCode(app, "VH001");
            app.Sales.Checkout("", new[] { Line(first.BookId, first.Quantity) }, "CARD", 0);
            app.Books.Delete(first.BookId);
            Check(app.Books.Search("VH001", 0).Count == 0, "ngừng kinh doanh");
            Check(app.Sales.Find(1).Lines.Any(l => l.BookId == first.BookId), "hóa đơn cũ còn nguyên");
        }

        private static void Import(AppServices app)
        {
            app.Auth.Login("kho", "kho123");
            var a = BookByCode(app, "TN001");
            var b = BookByCode(app, "VH003");
            int id = app.Imports.CreateReceipt(1, new[]
            {
                Line(a.BookId, 10, 30000), Line(b.BookId, 5, 40000), Line(a.BookId, 2, 30000)
            });
            Check(BookByCode(app, "TN001").Quantity == 12, "gộp dòng và cộng tồn");
            Check(BookByCode(app, "VH003").Quantity == b.Quantity + 5, "cộng tồn sách 2");
            Check(app.Imports.Receipts()[0].TotalAmount == 12 * 30000 + 5 * 40000, "tổng phiếu");
            Check(app.Imports.ReceiptLines(id).Count == 2, "chi tiết phiếu");

            int receipts = app.Imports.Receipts().Count;
            Rejects(() => app.Imports.CreateReceipt(1, new LineItem[0]), "phiếu rỗng");
            Rejects(() => app.Imports.CreateReceipt(1, new[] { Line(a.BookId, 0, 1) }), "số lượng 0");
            Rejects(() => app.Imports.CreateReceipt(999, new[] { Line(a.BookId, 1, 1) }), "NCC không tồn tại");
            Rejects(() => app.Imports.CreateReceipt(1, new[] { Line(a.BookId, 1, 1), Line(999, 1, 1) }), "sách không tồn tại");
            Check(app.Imports.Receipts().Count == receipts, "không phiếu nào được lưu dở");
            Check(BookByCode(app, "TN001").Quantity == 12, "tồn không đổi khi lỗi");
        }

        private static void Sales(AppServices app)
        {
            app.Auth.Login("banhang", "banhang123");
            var book = BookByCode(app, "IT001");
            Rejects(() => app.Sales.Checkout("", new[] { Line(book.BookId, 2) }, "CASH", 1000), "thiếu tiền");
            Rejects(() => app.Sales.Checkout("", new[] { Line(book.BookId, 1) }, "NỢ", 0), "hình thức lạ");
            Rejects(() => app.Sales.Checkout("", new LineItem[0], "CASH", 0), "giỏ rỗng");

            // Giá gửi từ giao diện (1 đồng) phải bị bỏ qua
            var invoice = app.Sales.Checkout("An", new[] { Line(book.BookId, 2, 1) }, "CASH", 300000);
            Check(invoice.TotalAmount == 240000, "tổng tiền theo giá CSDL");
            Check(invoice.ChangeAmount == 60000, "tiền thối");
            Check(BookByCode(app, "IT001").Quantity == book.Quantity - 2, "trừ tồn");
            var saved = app.Sales.Find(invoice.InvoiceId);
            Check(saved.Lines.Count == 1 && saved.Lines[0].UnitPrice == 120000, "chi tiết hóa đơn");

            var transfer = app.Sales.Checkout("", new[] { Line(book.BookId, 1) }, "TRANSFER", 0);
            Check(transfer.AmountPaid == 120000 && transfer.ChangeAmount == 0, "chuyển khoản");
            Check(transfer.CustomerName == "Khách lẻ", "tên mặc định");
        }

        private static void SaleRollback(AppServices app)
        {
            app.Auth.Login("banhang", "banhang123");
            var ok = BookByCode(app, "VH001");
            var low = BookByCode(app, "VH003");
            int count = app.Sales.Invoices().Count;
            Rejects(() => app.Sales.Checkout("", new[] { Line(ok.BookId, 1), Line(low.BookId, low.Quantity + 1) }, "CARD", 0), "vượt tồn");
            Rejects(() => app.Sales.Checkout("", new[] { Line(low.BookId, low.Quantity), Line(low.BookId, 1) }, "CARD", 0), "vượt tồn khi gộp dòng");
            Check(app.Sales.Invoices().Count == count, "không tạo hóa đơn");
            Check(BookByCode(app, "VH001").Quantity == ok.Quantity, "hoàn tác tồn dòng đầu");
        }

        private static void Reports(AppServices app)
        {
            app.Auth.Login("admin", "admin123");
            var from = new DateTime(2026, 10, 1);
            var to = new DateTime(2026, 11, 20);

            var months = app.Reports.Revenue(from, to, true);
            Check(months.Count == 2, "2 tháng");
            Check(months[0].Period == "2026-10" && months[0].Revenue == 230000, "tháng 10");
            Check(months[1].Period == "2026-11" && months[1].InvoiceCount == 2 && months[1].Revenue == 586000, "tháng 11, gồm ngày cuối");
            Check(app.Reports.Revenue(from, to, false).Count == 3, "3 ngày");
            Rejects(() => app.Reports.Revenue(to, from, false), "khoảng ngày ngược");

            var top = app.Reports.BestSellers(from, to, 2);
            Check(top.Count == 2 && top[0].Code == "VH001" && top[0].SoldQuantity == 7, "bán chạy nhất");
            Check(top[1].Code == "VH002" && top[1].SoldQuantity == 3, "hạng hai");

            Check(app.Reports.Stock(int.MaxValue).Count == 7, "tồn toàn bộ");
            var low = app.Reports.Stock(5);
            Check(low.Count == 2 && low[0].Code == "TN001" && low[1].StockValue == 4 * 60000, "sắp hết");
        }

        private static void Lengths(AppServices app)
        {
            app.Auth.Login("admin", "admin123");
            Rejects(() => app.Books.Add(new Book { Code = new string('A', 21), Title = "x", CategoryId = 1 }), "mã quá dài");
            Rejects(() => app.Books.AddCategory(new string('a', 101)), "thể loại quá dài");
            Rejects(() => app.Sales.Checkout(new string('a', 101), new[] { Line(1, 1) }, "CARD", 0), "tên khách quá dài");
            app.Books.AddCategory(new string('a', 100));
        }

        private static void Unicode(AppServices app)
        {
            app.Auth.Login("admin", "admin123");
            Check(app.Books.Search("Dế Mèn", 0).Single().Author == "Tô Hoài", "đọc tiếng Việt");
            const string title = "O'Henry; DROP TABLE Books; -- Đặng Thị Ngọc 📚";
            app.Books.Add(new Book { Code = "X1", Title = title, CategoryId = 1 });
            Check(BookByCode(app, "X1").Title == title, "lưu nguyên văn");
        }
    }
}
