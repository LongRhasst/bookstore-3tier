using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BookStore.BLL;
using BookStore.DTO;

namespace BookStore.GUI
{
    /// <summary>Báo cáo doanh thu, tồn kho, sách bán chạy.</summary>
    public class ReportsView : ViewBase
    {
        private readonly TabControl tabs = new TabControl { Dock = DockStyle.Fill };
        private readonly List<Action> refreshers = new List<Action>();

        public ReportsView(AppServices app) : base(app)
        {
            if (app.Session.Can(Permission.ViewRevenue)) AddRevenue();
            if (app.Session.Can(Permission.ViewStock)) AddStock();
            if (app.Session.Can(Permission.ViewBestSellers)) AddBestSellers();
            tabs.SelectedIndexChanged += (s, e) => Ui.Try(Reload);
            Controls.Add(tabs);
        }

        public override void Reload()
        {
            if (tabs.SelectedIndex >= 0) refreshers[tabs.SelectedIndex]();
        }

        private static DateTimePicker Date(DateTime value)
        {
            return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 120, Value = value };
        }

        private static DateTime StartOfRange() { return DateTime.Today.AddMonths(-2).AddDays(1 - DateTime.Today.Day); }

        private void AddPage(string title, Control content, Action refresh)
        {
            var page = new TabPage(title) { UseVisualStyleBackColor = true };
            page.Controls.Add(content);
            tabs.TabPages.Add(page);
            refreshers.Add(refresh);
        }

        private void AddRevenue()
        {
            var from = Date(StartOfRange());
            var to = Date(DateTime.Today);
            var byMonth = new CheckBox { Text = "Gộp theo tháng", AutoSize = true, Margin = new Padding(8) };
            var total = Ui.Label("");
            var grid = Ui.Grid("Period|Thời gian", "InvoiceCount|Số hóa đơn", "Revenue|Doanh thu");
            Action refresh = () =>
            {
                var rows = App.Reports.Revenue(from.Value, to.Value, byMonth.Checked);
                Ui.Bind(grid, rows);
                total.Text = "Tổng doanh thu: " + rows.Sum(r => r.Revenue).ToString("N0") + " đ";
            };
            AddPage("Doanh thu", Ui.Stack(grid,
                Ui.Bar(Ui.Label("Từ ngày"), from, Ui.Label("Đến ngày"), to, byMonth, Ui.Button("Xem", refresh), total)), refresh);
        }

        private void AddStock()
        {
            var lowOnly = new CheckBox { Text = "Chỉ sách sắp hết, tồn tối đa:", AutoSize = true, Margin = new Padding(8) };
            var limit = Ui.Number(100000, 5);
            var total = Ui.Label("");
            var grid = Ui.Grid("Code|Mã", "Title|Tên sách", "CategoryName|Thể loại", "Quantity|Tồn kho",
                "SalePrice|Giá bán", "StockValue|Giá trị tồn (giá bán)");
            Action refresh = () =>
            {
                var rows = App.Reports.Stock(lowOnly.Checked ? (int)limit.Value : int.MaxValue);
                Ui.Bind(grid, rows);
                total.Text = "Số cuốn: " + rows.Sum(r => r.Quantity).ToString("N0") +
                             " | Giá trị: " + rows.Sum(r => r.StockValue).ToString("N0") + " đ";
            };
            AddPage("Tồn kho", Ui.Stack(grid, Ui.Bar(lowOnly, limit, Ui.Button("Xem", refresh), total)), refresh);
        }

        private void AddBestSellers()
        {
            var from = Date(StartOfRange());
            var to = Date(DateTime.Today);
            var top = Ui.Number(1000, 10);
            top.Width = 70;
            var grid = Ui.Grid("Code|Mã", "Title|Tên sách", "SoldQuantity|Số lượng bán", "Revenue|Doanh thu");
            Action refresh = () => Ui.Bind(grid, App.Reports.BestSellers(from.Value, to.Value, (int)top.Value));
            AddPage("Sách bán chạy", Ui.Stack(grid,
                Ui.Bar(Ui.Label("Từ ngày"), from, Ui.Label("Đến ngày"), to, Ui.Label("Top"), top, Ui.Button("Xem", refresh))), refresh);
        }
    }

    /// <summary>Quản lý tài khoản và phân quyền (chỉ quản trị).</summary>
    public class UsersView : ViewBase
    {
        private static readonly Role[] Roles = { Role.Admin, Role.Warehouse, Role.Sales };
        private readonly DataGridView grid = Ui.Grid("Username|Tên đăng nhập", "FullName|Họ tên", "Role|Quyền", "IsActive|Đang hoạt động");

        public UsersView(AppServices app) : base(app)
        {
            grid.CellFormatting += (s, e) =>
            {
                if (e.Value is Role) { e.Value = MainForm.RoleName((Role)e.Value); e.FormattingApplied = true; }
                else if (e.Value is bool) { e.Value = (bool)e.Value ? "Có" : "Đã khóa"; e.FormattingApplied = true; }
            };
            Controls.Add(Ui.Stack(grid, Ui.Bar(
                Ui.Button("Thêm người dùng", () => Edit(null)),
                Ui.Button("Sửa / phân quyền", () =>
                {
                    var user = Ui.Selected<User>(grid);
                    if (user == null) throw new BusinessException("Hãy chọn người dùng.");
                    Edit(user);
                }))));
        }

        public override void Reload() { Ui.Bind(grid, App.Users.GetAll()); }

        private void Edit(User existing)
        {
            var username = new TextBox();
            var fullName = new TextBox();
            var password = new TextBox { UseSystemPasswordChar = true };
            var role = Ui.Combo(260);
            Ui.Fill(role, Roles.Select(MainForm.RoleName));
            var active = new CheckBox { Text = "Đang hoạt động", Checked = true, AutoSize = true };
            bool ok;
            if (existing == null)
            {
                ok = Ui.Dialog("Thêm người dùng",
                    () => App.Users.Add(username.Text, password.Text, fullName.Text, Roles[role.SelectedIndex]),
                    "Tên đăng nhập", username, "Họ tên", fullName, "Mật khẩu", password, "Quyền", role);
            }
            else
            {
                fullName.Text = existing.FullName;
                role.SelectedIndex = Array.IndexOf(Roles, existing.Role);
                active.Checked = existing.IsActive;
                ok = Ui.Dialog("Sửa: " + existing.Username,
                    () => App.Users.Update(existing.UserId, fullName.Text, Roles[role.SelectedIndex], active.Checked, password.Text),
                    "Họ tên", fullName, "Quyền", role, "Mật khẩu mới (bỏ trống nếu giữ)", password, "Trạng thái", active);
            }
            if (ok) Reload();
        }
    }
}
