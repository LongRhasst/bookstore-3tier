using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BookStore.BLL;
using BookStore.DTO;

namespace BookStore.GUI
{
    /// <summary>Lập phiếu nhập kho, tự cộng số lượng tồn.</summary>
    public class ImportView : ViewBase
    {
        private readonly ComboBox supplier = Ui.Combo(280);
        private readonly ComboBox book = Ui.Combo(300);
        private readonly NumericUpDown quantity = Ui.Number(100000, 1);
        private readonly NumericUpDown cost = Ui.Number(1000000000, 0);
        private readonly Label total = Ui.Label("Tổng tiền: 0 đ");
        private readonly DataGridView lines = Ui.Grid("BookTitle|Sách", "Quantity|SL", "UnitPrice|Giá nhập", "Amount|Thành tiền");
        private readonly DataGridView history = Ui.Grid("ReceiptId|Số phiếu", "CreatedAt|Ngày", "SupplierName|Nhà cung cấp",
            "UserName|Người lập", "TotalAmount|Tổng tiền");
        private readonly List<LineItem> cart = new List<LineItem>();

        public ImportView(AppServices app) : base(app)
        {
            quantity.Width = 80;
            total.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            var head = Ui.Bar(Ui.Label("Nhà cung cấp"), supplier, Ui.Button("Thêm NCC", AddSupplier));
            var entry = Ui.Bar(Ui.Label("Sách"), book);
            var amounts = Ui.Bar(Ui.Label("Số lượng"), quantity, Ui.Label("Giá nhập"), cost, Ui.Button("Thêm dòng", AddLine));
            var actions = Ui.Bar(Ui.Button("Xóa dòng", RemoveLine), Ui.Button("Lưu phiếu nhập", Save), total);
            var form = Ui.Group("Phiếu nhập mới", Ui.Stack(lines, head, entry, amounts, actions));
            var list = Ui.Group("Phiếu đã lập (bấm đúp để xem chi tiết)", history);
            history.CellDoubleClick += (s, e) => Ui.Try(ShowDetail);
            Controls.Add(Ui.Split(form, list, 48));
        }

        public override void Reload()
        {
            var s = supplier.SelectedIndex;
            var b = book.SelectedIndex;
            Ui.Fill(supplier, App.Imports.Suppliers());
            Ui.Fill(book, App.Books.Search("", 0));
            if (s >= 0 && s < supplier.Items.Count) supplier.SelectedIndex = s;
            if (b >= 0 && b < book.Items.Count) book.SelectedIndex = b;
            Ui.Bind(history, App.Imports.Receipts());
            RefreshCart();
        }

        private void RefreshCart()
        {
            Ui.Bind(lines, cart.ToList());
            total.Text = "Tổng tiền: " + cart.Sum(l => l.Amount).ToString("N0") + " đ";
        }

        private void AddSupplier()
        {
            var name = new TextBox();
            var phone = new TextBox();
            var address = new TextBox();
            if (Ui.Dialog("Thêm nhà cung cấp",
                    () => App.Imports.AddSupplier(new Supplier { Name = name.Text, Phone = phone.Text, Address = address.Text }),
                    "Tên", name, "Điện thoại", phone, "Địa chỉ", address))
                Reload();
        }

        private void AddLine()
        {
            var selected = book.SelectedItem as Book;
            if (selected == null) throw new BusinessException("Chưa chọn sách.");
            if (quantity.Value < 1) throw new BusinessException("Số lượng phải lớn hơn 0.");
            var line = cart.FirstOrDefault(l => l.BookId == selected.BookId);
            if (line == null) cart.Add(line = new LineItem { BookId = selected.BookId, BookTitle = selected.Title });
            line.Quantity += (int)quantity.Value;
            line.UnitPrice = (long)cost.Value;
            RefreshCart();
        }

        private void RemoveLine()
        {
            var line = Ui.Selected<LineItem>(lines);
            if (line == null) return;
            cart.Remove(line);
            RefreshCart();
        }

        private void Save()
        {
            var selected = supplier.SelectedItem as Supplier;
            int id = App.Imports.CreateReceipt(selected == null ? 0 : selected.SupplierId, cart);
            cart.Clear();
            Reload();
            Ui.Info("Đã lưu phiếu nhập số " + id + " và cập nhật tồn kho.");
        }

        private void ShowDetail()
        {
            var receipt = Ui.Selected<ImportReceipt>(history);
            if (receipt == null) return;
            var text = new StringBuilder();
            text.AppendLine("PHIẾU NHẬP SỐ " + receipt.ReceiptId);
            text.AppendLine("Nhà cung cấp: " + receipt.SupplierName);
            text.AppendLine();
            foreach (var l in App.Imports.ReceiptLines(receipt.ReceiptId))
                text.AppendLine(l.BookTitle + ": " + l.Quantity + " x " + l.UnitPrice.ToString("N0") + " = " + l.Amount.ToString("N0"));
            text.AppendLine();
            text.AppendLine("Tổng cộng: " + receipt.TotalAmount.ToString("N0") + " đ");
            Ui.Info(text.ToString());
        }
    }

    /// <summary>Bán hàng: giỏ hàng, hóa đơn và thanh toán.</summary>
    public class SalesView : ViewBase
    {
        private static readonly string[] MethodCodes = { "CASH", "TRANSFER", "CARD" };

        private readonly ComboBox book = Ui.Combo(300);
        private readonly NumericUpDown quantity = Ui.Number(100000, 1);
        private readonly Label info = Ui.Label("");
        private readonly TextBox customer = new TextBox { Width = 180 };
        private readonly ComboBox method = Ui.Combo(120);
        private readonly NumericUpDown paid = Ui.Number(100000000000000m, 0);
        private readonly Label total = Ui.Label("Tổng tiền: 0 đ");
        private readonly DataGridView lines = Ui.Grid("BookTitle|Sách", "Quantity|SL", "UnitPrice|Đơn giá", "Amount|Thành tiền");
        private readonly DataGridView history = Ui.Grid("InvoiceId|Số HĐ", "CreatedAt|Ngày", "CustomerName|Khách hàng",
            "TotalAmount|Tổng tiền");
        private readonly List<LineItem> cart = new List<LineItem>();

        public SalesView(AppServices app) : base(app)
        {
            quantity.Width = 80;
            total.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            total.ForeColor = Color.DarkRed;
            Ui.Fill(method, new[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            method.SelectedIndexChanged += (s, e) => paid.Enabled = method.SelectedIndex == 0;
            book.SelectedIndexChanged += (s, e) => ShowStock();

            var entry = Ui.Bar(Ui.Label("Sách"), book, Ui.Label("SL"), quantity, Ui.Button("Thêm vào giỏ", AddLine));
            var stock = Ui.Bar(info);
            var buyer = Ui.Bar(Ui.Label("Khách hàng"), customer);
            var pay = Ui.Bar(Ui.Label("Thanh toán"), method, Ui.Label("Khách đưa"), paid);
            var actions = Ui.Bar(Ui.Button("Xóa dòng", RemoveLine), Ui.Button("Thanh toán", Checkout), total);
            var form = Ui.Group("Hóa đơn mới", Ui.Stack(lines, entry, stock, buyer, pay, actions));
            var list = Ui.Group("Hóa đơn đã bán (bấm đúp để xem)", history);
            history.CellDoubleClick += (s, e) => Ui.Try(() =>
            {
                var invoice = Ui.Selected<Invoice>(history);
                if (invoice != null) Ui.Info(Receipt(App.Sales.Find(invoice.InvoiceId)));
            });
            Controls.Add(Ui.Split(form, list, 55));
        }

        public override void Reload()
        {
            var selected = book.SelectedItem as Book;
            var books = App.Books.Search("", 0);
            Ui.Fill(book, books);
            if (selected != null)
            {
                int index = books.FindIndex(b => b.BookId == selected.BookId);
                if (index >= 0) book.SelectedIndex = index;
            }
            // Giá trong giỏ cập nhật theo giá hiện hành
            foreach (var line in cart)
            {
                var current = books.Find(b => b.BookId == line.BookId);
                if (current != null) line.UnitPrice = current.SalePrice;
            }
            Ui.Bind(history, App.Sales.Invoices());
            RefreshCart();
        }

        private void ShowStock()
        {
            var b = book.SelectedItem as Book;
            info.Text = b == null ? "" : "Giá: " + b.SalePrice.ToString("N0") + " đ | Còn: " + b.Quantity;
        }

        private void RefreshCart()
        {
            Ui.Bind(lines, cart.ToList());
            total.Text = "Tổng tiền: " + cart.Sum(l => l.Amount).ToString("N0") + " đ";
        }

        private void AddLine()
        {
            var selected = book.SelectedItem as Book;
            if (selected == null) throw new BusinessException("Chưa chọn sách.");
            if (quantity.Value < 1) throw new BusinessException("Số lượng phải lớn hơn 0.");
            var line = cart.FirstOrDefault(l => l.BookId == selected.BookId);
            int wanted = (line == null ? 0 : line.Quantity) + (int)quantity.Value;
            if (wanted > selected.Quantity) throw new BusinessException("Chỉ còn " + selected.Quantity + " cuốn trong kho.");
            if (line == null)
                cart.Add(line = new LineItem { BookId = selected.BookId, BookTitle = selected.Title, UnitPrice = selected.SalePrice });
            line.Quantity = wanted;
            RefreshCart();
        }

        private void RemoveLine()
        {
            var line = Ui.Selected<LineItem>(lines);
            if (line == null) return;
            cart.Remove(line);
            RefreshCart();
        }

        private void Checkout()
        {
            // Nếu giá đã đổi so với giỏ hàng đang hiển thị thì cho người bán xem lại trước
            var books = App.Books.Search("", 0);
            if (cart.Any(l => books.Any(b => b.BookId == l.BookId && b.SalePrice != l.UnitPrice)))
            {
                Reload();
                throw new BusinessException("Giá sách vừa thay đổi. Hãy kiểm tra lại tổng tiền.");
            }
            var invoice = App.Sales.Checkout(customer.Text, cart, MethodCodes[method.SelectedIndex], (long)paid.Value);
            cart.Clear();
            customer.Clear();
            paid.Value = 0;
            Reload();
            Ui.Info(Receipt(invoice));
        }

        internal static string Receipt(Invoice invoice)
        {
            var text = new StringBuilder();
            text.AppendLine("HÓA ĐƠN BÁN SÁCH SỐ " + invoice.InvoiceId);
            text.AppendLine("Ngày: " + invoice.CreatedAt.ToString("dd/MM/yyyy HH:mm"));
            text.AppendLine("Khách hàng: " + invoice.CustomerName);
            text.AppendLine("Nhân viên: " + invoice.UserName);
            text.AppendLine();
            foreach (var l in invoice.Lines)
                text.AppendLine(l.BookTitle + ": " + l.Quantity + " x " + l.UnitPrice.ToString("N0") + " = " + l.Amount.ToString("N0"));
            text.AppendLine();
            text.AppendLine("Tổng cộng: " + invoice.TotalAmount.ToString("N0") + " đ");
            int m = System.Array.IndexOf(MethodCodes, invoice.PaymentMethod);
            text.AppendLine("Hình thức: " + new[] { "Tiền mặt", "Chuyển khoản", "Thẻ" }[m]);
            text.AppendLine("Khách đưa: " + invoice.AmountPaid.ToString("N0") + " đ");
            text.AppendLine("Tiền thối: " + invoice.ChangeAmount.ToString("N0") + " đ");
            return text.ToString();
        }
    }
}
