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
            var list = Query("SELECT * FROM Users WHERE Username = ?", Map, username);
            return list.Count == 0 ? null : list[0];
        }

        public User Find(int userId)
        {
            var list = Query("SELECT * FROM Users WHERE UserId = ?", Map, userId);
            return list.Count == 0 ? null : list[0];
        }

        public List<User> GetAll() { return Query("SELECT * FROM Users ORDER BY Username", Map); }

        public int Add(User u)
        {
            return Insert("INSERT INTO Users(Username, PasswordHash, FullName, RoleId, IsActive) VALUES(?,?,?,?,?)",
                u.Username, u.PasswordHash, u.FullName, u.Role, u.IsActive);
        }

        public void Update(User u)
        {
            Execute("UPDATE Users SET FullName = ?, RoleId = ?, IsActive = ? WHERE UserId = ?",
                u.FullName, u.Role, u.IsActive, u.UserId);
        }

        public void SetPassword(int userId, string hash)
        {
            Execute("UPDATE Users SET PasswordHash = ? WHERE UserId = ?", hash, userId);
        }
    }

    public class CategoryDal : Repository
    {
        public CategoryDal(Database database) : base(database) { }

        public List<Category> GetAll()
        {
            return Query("SELECT * FROM Categories ORDER BY Name",
                delegate(Row r) { return new Category { CategoryId = r.Int("CategoryId"), Name = r.Text("Name") }; });
        }

        public int Add(string name) { return Insert("INSERT INTO Categories(Name) VALUES(?)", name); }

        public void Update(int oldId, int newId, string name)
        {
            using (var db = Database.Open())
            {
                db.InTransaction(delegate
                {
                    if (db.Scalar("SELECT COUNT(*) AS v FROM Categories WHERE CategoryId = ?", oldId) == 0)
                        throw new DataException(0, "Không tìm thấy thể loại.");

                    if (oldId == newId)
                    {
                        db.Execute("UPDATE Categories SET Name = ? WHERE CategoryId = ?", name, oldId);
                        return;
                    }

                    db.Execute("SET IDENTITY_INSERT dbo.Categories ON");
                    try
                    {
                        db.Execute("INSERT INTO dbo.Categories(CategoryId, Name) VALUES(?, ?)", newId, name);
                        db.Execute("UPDATE dbo.Books SET CategoryId = ? WHERE CategoryId = ?", newId, oldId);
                        db.Execute("DELETE FROM dbo.Categories WHERE CategoryId = ?", oldId);
                    }
                    finally { db.Execute("SET IDENTITY_INSERT dbo.Categories OFF"); }
                });
            }
        }

        public void Delete(int id) { Execute("DELETE FROM Categories WHERE CategoryId = ?", id); }

        public bool HasBooks(int id)
        {
            return Scalar("SELECT COUNT(*) AS v FROM Books WHERE CategoryId = ?", id) > 0;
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
            "SELECT b.*, c.Name AS CategoryName FROM Books b JOIN Categories c ON c.CategoryId = b.CategoryId " +
            "WHERE b.IsActive = 1";

        /// <summary>Lấy sách đang kinh doanh, có thể lọc theo thể loại (0 = tất cả) và từ khóa.</summary>
        public List<Book> Search(string keyword, int categoryId)
        {
            var all = Query(Select + " AND (? = 0 OR b.CategoryId = ?) ORDER BY b.Code", Map, categoryId, categoryId);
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
            var list = Query(Select + " AND b.BookId = ?", Map, bookId);
            return list.Count == 0 ? null : list[0];
        }

        public int Add(Book b)
        {
            // Số lượng luôn bắt đầu từ 0, chỉ tăng qua phiếu nhập
            return Insert("INSERT INTO Books(Code, Title, Author, Publisher, CategoryId, SalePrice) VALUES(?,?,?,?,?,?)",
                b.Code, b.Title, b.Author, b.Publisher, b.CategoryId, b.SalePrice);
        }

        /// <summary>Cập nhật thông tin mô tả (không đụng tới giá và số lượng).</summary>
        public void Update(Book b)
        {
            Execute("UPDATE Books SET Code = ?, Title = ?, Author = ?, Publisher = ?, CategoryId = ? WHERE BookId = ?",
                b.Code, b.Title, b.Author, b.Publisher, b.CategoryId, b.BookId);
        }

        public void ChangePrice(int bookId, long newPrice, int userId, DateTime at)
        {
            using (var db = Database.Open())
            {
                db.InTransaction(delegate
                {
                    long old = db.Scalar("SELECT SalePrice AS v FROM Books WHERE BookId = ?", bookId);
                    if (old == newPrice) return;
                    db.Execute("UPDATE Books SET SalePrice = ? WHERE BookId = ?", newPrice, bookId);
                    db.Execute("INSERT INTO PriceHistory(BookId, OldPrice, NewPrice, ChangedAt, UserId) VALUES(?,?,?,?,?)",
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
                        "SELECT (SELECT COUNT(*) FROM InvoiceDetails WHERE BookId = ?) + " +
                        "(SELECT COUNT(*) FROM ImportDetails WHERE BookId = ?) AS v", bookId, bookId);
                    db.Execute(used > 0 ? "UPDATE Books SET IsActive = 0 WHERE BookId = ?"
                                        : "DELETE FROM Books WHERE BookId = ?", bookId);
                });
            }
        }
    }

    public class SupplierDal : Repository
    {
        public SupplierDal(Database database) : base(database) { }

        public List<Supplier> GetAll()
        {
            return Query("SELECT * FROM Suppliers ORDER BY Name", delegate(Row r)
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
            return Insert("INSERT INTO Suppliers(Name, Phone, Address) VALUES(?,?,?)", s.Name, s.Phone, s.Address);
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
                    id = db.Insert("INSERT INTO ImportReceipts(SupplierId, UserId, CreatedAt, TotalAmount) VALUES(?,?,?,?)",
                        receipt.SupplierId, receipt.UserId, receipt.CreatedAt, receipt.TotalAmount);
                    foreach (var line in receipt.Lines)
                    {
                        if (db.Execute("UPDATE Books SET Quantity = Quantity + ? WHERE BookId = ? AND IsActive = 1",
                                line.Quantity, line.BookId) != 1)
                            throw new DataException(0, "Sách không tồn tại hoặc đã ngừng kinh doanh.");
                        db.Execute("INSERT INTO ImportDetails(ReceiptId, BookId, Quantity, UnitCost) VALUES(?,?,?,?)",
                            id, line.BookId, line.Quantity, line.UnitPrice);
                    }
                });
            }
            return id;
        }

        public List<ImportReceipt> GetAll()
        {
            return Query(
                "SELECT r.*, s.Name AS SupplierName, u.FullName AS UserName FROM ImportReceipts r " +
                "JOIN Suppliers s ON s.SupplierId = r.SupplierId JOIN Users u ON u.UserId = r.UserId " +
                "ORDER BY r.ReceiptId DESC",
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
                "SELECT d.BookId, b.Title, d.Quantity, d.UnitCost AS Price FROM ImportDetails d " +
                "JOIN Books b ON b.BookId = d.BookId WHERE d.ReceiptId = ? ORDER BY b.Title",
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
                        "INSERT INTO Invoices(UserId, CustomerName, CreatedAt, TotalAmount, PaymentMethod, AmountPaid, ChangeAmount) " +
                        "VALUES(?,?,?,?,?,?,?)",
                        invoice.UserId, invoice.CustomerName, invoice.CreatedAt, invoice.TotalAmount,
                        invoice.PaymentMethod, invoice.AmountPaid, invoice.ChangeAmount);
                    foreach (var line in invoice.Lines)
                    {
                        if (db.Execute(
                                "UPDATE Books SET Quantity = Quantity - ? WHERE BookId = ? AND IsActive = 1 AND Quantity >= ? AND SalePrice = ?",
                                line.Quantity, line.BookId, line.Quantity, line.UnitPrice) != 1)
                            throw new DataException(0,
                                "Không đủ tồn kho hoặc giá vừa thay đổi: " + line.BookTitle + ". Hãy tải lại danh sách sách.");
                        db.Execute("INSERT INTO InvoiceDetails(InvoiceId, BookId, Quantity, UnitPrice) VALUES(?,?,?,?)",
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
            "SELECT i.*, u.FullName AS UserName FROM Invoices i JOIN Users u ON u.UserId = i.UserId";

        public List<Invoice> GetAll() { return Query(Select + " ORDER BY i.InvoiceId DESC", Map); }

        public Invoice Find(int invoiceId)
        {
            var list = Query(Select + " WHERE i.InvoiceId = ?", Map, invoiceId);
            if (list.Count == 0) return null;
            list[0].Lines = Query(
                "SELECT d.BookId, b.Title, d.Quantity, d.UnitPrice AS Price FROM InvoiceDetails d " +
                "JOIN Books b ON b.BookId = d.BookId WHERE d.InvoiceId = ? ORDER BY b.Title",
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
            string period = "CONVERT(CHAR(" + length + "), CreatedAt, 23)";
            return Query(
                "SELECT " + period + " AS Period, COUNT(*) AS Cnt, SUM(TotalAmount) AS Revenue " +
                "FROM Invoices WHERE CreatedAt >= ? AND CreatedAt < ? GROUP BY " + period + " ORDER BY Period",
                delegate(Row r)
                {
                    return new RevenueRow { Period = r.Text("Period"), InvoiceCount = r.Int("Cnt"), Revenue = r.Long("Revenue") };
                }, from, toExclusive);
        }

        public List<StockRow> Stock(int maxQuantity)
        {
            return Query(
                "SELECT b.Code, b.Title, c.Name AS CategoryName, b.Quantity, b.SalePrice, b.Quantity * b.SalePrice AS StockValue " +
                "FROM Books b JOIN Categories c ON c.CategoryId = b.CategoryId " +
                "WHERE b.IsActive = 1 AND b.Quantity <= ? ORDER BY b.Quantity, b.Code",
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
                "SELECT TOP (?) b.Code, b.Title, SUM(d.Quantity) AS Sold, SUM(d.Quantity * d.UnitPrice) AS Revenue " +
                "FROM InvoiceDetails d JOIN Invoices i ON i.InvoiceId = d.InvoiceId JOIN Books b ON b.BookId = d.BookId " +
                "WHERE i.CreatedAt >= ? AND i.CreatedAt < ? GROUP BY b.BookId, b.Code, b.Title " +
                "ORDER BY Sold DESC, Revenue DESC, b.Code",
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
