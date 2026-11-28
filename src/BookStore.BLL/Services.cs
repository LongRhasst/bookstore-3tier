using System;
using System.Collections.Generic;
using BookStore.DAL;
using BookStore.DTO;

namespace BookStore.BLL
{
    internal static class Validate
    {
        public const long MaxMoney = 1000000000L;
        public const int MaxQuantity = 100000;

        public static string Required(string value, string field, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new BusinessException(field + " không được để trống.");
            return Optional(value, field, maxLength);
        }

        /// <summary>Độ dài tối đa khớp với cột trong script SQL Server.</summary>
        public static string Optional(string value, string field, int maxLength)
        {
            string text = (value ?? "").Trim();
            if (text.Length > maxLength) throw new BusinessException(field + " tối đa " + maxLength + " ký tự.");
            return text;
        }

        public static void Money(long value, string field)
        {
            if (value < 0 || value > MaxMoney) throw new BusinessException(field + " phải từ 0 đến " + MaxMoney.ToString("N0") + ".");
        }

        public static void Password(string password)
        {
            if (password == null || password.Length < 6) throw new BusinessException("Mật khẩu phải có ít nhất 6 ký tự.");
        }

        /// <summary>Gộp các dòng trùng sách và kiểm tra số lượng, đơn giá.</summary>
        public static List<LineItem> Lines(IEnumerable<LineItem> lines)
        {
            var result = new List<LineItem>();
            var byBook = new Dictionary<int, LineItem>();
            foreach (var line in lines ?? new LineItem[0])
            {
                if (line.Quantity <= 0 || line.Quantity > MaxQuantity)
                    throw new BusinessException("Số lượng phải từ 1 đến " + MaxQuantity.ToString("N0") + ".");
                Money(line.UnitPrice, "Đơn giá");
                LineItem existing;
                if (byBook.TryGetValue(line.BookId, out existing))
                {
                    if (existing.UnitPrice != line.UnitPrice)
                        throw new BusinessException("Cùng một sách không được có hai đơn giá khác nhau.");
                    existing.Quantity += line.Quantity;
                    if (existing.Quantity > MaxQuantity) throw new BusinessException("Số lượng quá lớn.");
                    continue;
                }
                var copy = new LineItem
                {
                    BookId = line.BookId, BookTitle = line.BookTitle,
                    Quantity = line.Quantity, UnitPrice = line.UnitPrice
                };
                byBook.Add(copy.BookId, copy);
                result.Add(copy);
            }
            if (result.Count == 0) throw new BusinessException("Phiếu chưa có dòng sách nào.");
            return result;
        }

        public static long Total(List<LineItem> lines)
        {
            long total = 0;
            foreach (var line in lines) total = checked(total + line.Amount);
            return total;
        }

        /// <summary>Chạy lệnh ghi và đổi lỗi CSDL thành thông báo dễ hiểu.</summary>
        public static T Save<T>(Func<T> action, string duplicateMessage)
        {
            try { return action(); }
            catch (DataException ex)
            {
                if (ex.IsConstraintViolation) throw new BusinessException(duplicateMessage);
                throw new BusinessException(ex.Message);
            }
        }
    }

    public class BookService
    {
        private readonly BookDal books;
        private readonly CategoryDal categories;
        private readonly Session session;

        public BookService(BookDal books, CategoryDal categories, Session session)
        {
            this.books = books; this.categories = categories; this.session = session;
        }

        public List<Book> Search(string keyword, int categoryId)
        {
            session.Require(Permission.ViewBooks);
            return books.Search(keyword, categoryId);
        }

        public List<Category> Categories()
        {
            session.Require(Permission.ViewBooks);
            return categories.GetAll();
        }

        private static void Check(Book b)
        {
            b.Code = Validate.Required(b.Code, "Mã sách", 20).ToUpperInvariant();
            b.Title = Validate.Required(b.Title, "Tên sách", 200);
            b.Author = Validate.Optional(b.Author, "Tác giả", 100);
            b.Publisher = Validate.Optional(b.Publisher, "Nhà xuất bản", 100);
            if (b.CategoryId <= 0) throw new BusinessException("Chưa chọn thể loại.");
        }

        public int Add(Book book)
        {
            session.Require(Permission.ManageBooks);
            Check(book);
            Validate.Money(book.SalePrice, "Giá bán");
            return Validate.Save(() => books.Add(book), "Mã sách đã tồn tại.");
        }

        public void Update(Book book)
        {
            session.Require(Permission.ManageBooks);
            Check(book);
            Validate.Save(() => { books.Update(book); return 0; }, "Mã sách đã tồn tại.");
        }

        public void ChangePrice(int bookId, long newPrice)
        {
            var user = session.Require(Permission.ManageBooks);
            Validate.Money(newPrice, "Giá bán");
            if (books.Find(bookId) == null) throw new BusinessException("Không tìm thấy sách.");
            books.ChangePrice(bookId, newPrice, user.UserId, DateTime.Now);
        }

        public void Delete(int bookId)
        {
            session.Require(Permission.ManageBooks);
            var book = books.Find(bookId);
            if (book == null) throw new BusinessException("Không tìm thấy sách.");
            if (book.Quantity > 0) throw new BusinessException("Sách còn tồn kho, không thể xóa.");
            books.Delete(bookId);
        }

        public int AddCategory(string name)
        {
            session.Require(Permission.ManageBooks);
            string n = Validate.Required(name, "Tên thể loại", 100);
            return Validate.Save(() => categories.Add(n), "Thể loại đã tồn tại.");
        }

        public void RenameCategory(int id, string name)
        {
            session.Require(Permission.ManageBooks);
            string n = Validate.Required(name, "Tên thể loại", 100);
            Validate.Save(() => { categories.Rename(id, n); return 0; }, "Thể loại đã tồn tại.");
        }

        public void DeleteCategory(int id)
        {
            session.Require(Permission.ManageBooks);
            if (categories.HasBooks(id)) throw new BusinessException("Thể loại đang có sách, không thể xóa.");
            Validate.Save(() => { categories.Delete(id); return 0; }, "Thể loại đang được sử dụng.");
        }
    }

    public class ImportService
    {
        private readonly ImportDal imports;
        private readonly SupplierDal suppliers;
        private readonly Session session;

        public ImportService(ImportDal imports, SupplierDal suppliers, Session session)
        {
            this.imports = imports; this.suppliers = suppliers; this.session = session;
        }

        public List<Supplier> Suppliers()
        {
            session.Require(Permission.ImportStock);
            return suppliers.GetAll();
        }

        public int AddSupplier(Supplier s)
        {
            session.Require(Permission.ImportStock);
            s.Name = Validate.Required(s.Name, "Tên nhà cung cấp", 150);
            s.Phone = Validate.Optional(s.Phone, "Điện thoại", 20);
            s.Address = Validate.Optional(s.Address, "Địa chỉ", 200);
            return Validate.Save(() => suppliers.Add(s), "Nhà cung cấp đã tồn tại.");
        }

        public int CreateReceipt(int supplierId, IEnumerable<LineItem> lines)
        {
            var user = session.Require(Permission.ImportStock);
            if (supplierId <= 0) throw new BusinessException("Chưa chọn nhà cung cấp.");
            var checkedLines = Validate.Lines(lines);
            var receipt = new ImportReceipt
            {
                SupplierId = supplierId, UserId = user.UserId, CreatedAt = DateTime.Now,
                Lines = checkedLines, TotalAmount = Validate.Total(checkedLines)
            };
            return Validate.Save(() => imports.Create(receipt), "Dữ liệu phiếu nhập không hợp lệ.");
        }

        public List<ImportReceipt> Receipts()
        {
            session.Require(Permission.ImportStock);
            return imports.GetAll();
        }

        public List<LineItem> ReceiptLines(int receiptId)
        {
            session.Require(Permission.ImportStock);
            return imports.GetLines(receiptId);
        }
    }

    public class SalesService
    {
        private readonly InvoiceDal invoices;
        private readonly BookDal books;
        private readonly Session session;

        public SalesService(InvoiceDal invoices, BookDal books, Session session)
        {
            this.invoices = invoices; this.books = books; this.session = session;
        }

        /// <summary>
        /// Lập hóa đơn và thanh toán. Đơn giá luôn lấy từ CSDL, không tin giá do giao diện gửi lên.
        /// amountPaid chỉ dùng với tiền mặt; chuyển khoản/thẻ thu đúng bằng tổng tiền.
        /// </summary>
        public Invoice Checkout(string customerName, IEnumerable<LineItem> cart, string paymentMethod, long amountPaid)
        {
            var user = session.Require(Permission.Sell);
            if (paymentMethod != "CASH" && paymentMethod != "TRANSFER" && paymentMethod != "CARD")
                throw new BusinessException("Hình thức thanh toán không hợp lệ.");

            var priced = new List<LineItem>();
            foreach (var item in cart ?? new LineItem[0])
            {
                var book = books.Find(item.BookId);
                if (book == null) throw new BusinessException("Sách không tồn tại hoặc đã ngừng kinh doanh.");
                priced.Add(new LineItem
                {
                    BookId = book.BookId, BookTitle = book.Title,
                    Quantity = item.Quantity, UnitPrice = book.SalePrice
                });
            }
            var lines = Validate.Lines(priced);
            long total = Validate.Total(lines);

            if (paymentMethod != "CASH") amountPaid = total;
            if (amountPaid < total) throw new BusinessException("Tiền khách đưa chưa đủ (cần " + total.ToString("N0") + " đ).");

            var invoice = new Invoice
            {
                UserId = user.UserId, UserName = user.FullName,
                CustomerName = string.IsNullOrWhiteSpace(customerName) ? "Khách lẻ" : Validate.Optional(customerName, "Tên khách hàng", 100),
                CreatedAt = DateTime.Now, Lines = lines, TotalAmount = total,
                PaymentMethod = paymentMethod, AmountPaid = amountPaid, ChangeAmount = amountPaid - total
            };
            invoice.InvoiceId = Validate.Save(() => invoices.Create(invoice), "Dữ liệu hóa đơn không hợp lệ.");
            return invoice;
        }

        public List<Invoice> Invoices()
        {
            session.Require(Permission.Sell);
            return invoices.GetAll();
        }

        public Invoice Find(int invoiceId)
        {
            session.Require(Permission.Sell);
            return invoices.Find(invoiceId);
        }
    }

    public class ReportService
    {
        private readonly ReportDal reports;
        private readonly Session session;

        public ReportService(ReportDal reports, Session session) { this.reports = reports; this.session = session; }

        private static void CheckRange(DateTime from, DateTime to)
        {
            if (from.Date > to.Date) throw new BusinessException("Ngày bắt đầu phải trước ngày kết thúc.");
        }

        public List<RevenueRow> Revenue(DateTime from, DateTime to, bool byMonth)
        {
            session.Require(Permission.ViewRevenue);
            CheckRange(from, to);
            return reports.Revenue(from.Date, to.Date.AddDays(1), byMonth);
        }

        public List<StockRow> Stock(int maxQuantity)
        {
            session.Require(Permission.ViewStock);
            return reports.Stock(maxQuantity);
        }

        public List<BestSellerRow> BestSellers(DateTime from, DateTime to, int top)
        {
            session.Require(Permission.ViewBestSellers);
            CheckRange(from, to);
            return reports.BestSellers(from.Date, to.Date.AddDays(1), Math.Max(1, top));
        }
    }

    public class UserService
    {
        private readonly UserDal users;
        private readonly Session session;

        public UserService(UserDal users, Session session) { this.users = users; this.session = session; }

        public List<User> GetAll()
        {
            session.Require(Permission.ManageUsers);
            return users.GetAll();
        }

        public int Add(string username, string password, string fullName, Role role)
        {
            session.Require(Permission.ManageUsers);
            var user = new User
            {
                Username = Validate.Required(username, "Tên đăng nhập", 50),
                FullName = Validate.Required(fullName, "Họ tên", 100),
                Role = role, IsActive = true
            };
            Validate.Password(password);
            user.PasswordHash = PasswordHasher.Hash(password);
            return Validate.Save(() => users.Add(user), "Tên đăng nhập đã tồn tại.");
        }

        /// <summary>Sửa họ tên, quyền, khóa/mở khóa; mật khẩu mới để trống nghĩa là giữ nguyên.</summary>
        public void Update(int userId, string fullName, Role role, bool isActive, string newPassword)
        {
            var me = session.Require(Permission.ManageUsers);
            var user = users.Find(userId);
            if (user == null) throw new BusinessException("Không tìm thấy người dùng.");
            if (userId == me.UserId && (role != Role.Admin || !isActive))
                throw new BusinessException("Không thể tự khóa hoặc tự bỏ quyền quản trị của mình.");
            user.FullName = Validate.Required(fullName, "Họ tên", 100);
            user.Role = role;
            user.IsActive = isActive;
            bool reset = !string.IsNullOrEmpty(newPassword);
            if (reset) Validate.Password(newPassword);
            users.Update(user);
            if (reset) users.SetPassword(userId, PasswordHasher.Hash(newPassword));
        }
    }

    /// <summary>Điểm lắp ráp: tầng giao diện chỉ làm việc với lớp này, không gọi trực tiếp DAL.</summary>
    public class AppServices
    {
        public Session Session { get; private set; }
        public AuthService Auth { get; private set; }
        public BookService Books { get; private set; }
        public ImportService Imports { get; private set; }
        public SalesService Sales { get; private set; }
        public ReportService Reports { get; private set; }
        public UserService Users { get; private set; }

        /// <summary>Dùng tệp SQLite, tự tạo từ script nếu chưa có.</summary>
        public static AppServices ForSqlite(string databasePath, string scriptFolder)
        {
            var database = Database.Sqlite(databasePath);
            database.EnsureCreated(scriptFolder);
            return new AppServices(database);
        }

        /// <summary>Dùng SQL Server đã được tạo bằng BookStore_SQLServer.sql.</summary>
        public static AppServices ForSqlServer(string connectionString)
        {
            var database = Database.SqlServer(connectionString);
            database.CheckSqlServer();
            return new AppServices(database);
        }

        private AppServices(Database database)
        {
            Session = new Session();
            var userDal = new UserDal(database);
            var bookDal = new BookDal(database);
            Auth = new AuthService(userDal, Session);
            Books = new BookService(bookDal, new CategoryDal(database), Session);
            Imports = new ImportService(new ImportDal(database), new SupplierDal(database), Session);
            Sales = new SalesService(new InvoiceDal(database), bookDal, Session);
            Reports = new ReportService(new ReportDal(database), Session);
            Users = new UserService(userDal, Session);
        }
    }
}
