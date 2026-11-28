using System;
using System.Drawing;
using System.Windows.Forms;
using BookStore.BLL;
using BookStore.DTO;

namespace BookStore.GUI
{
    public class LoginForm : Form
    {
        public LoginForm(AppServices app)
        {
            Text = "Đăng nhập - Quản lý cửa hàng sách";
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(380, 190);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            var user = new TextBox { Left = 140, Top = 55, Width = 210 };
            var password = new TextBox { Left = 140, Top = 95, Width = 210, UseSystemPasswordChar = true };
            var login = new Button { Text = "Đăng nhập", Left = 140, Top = 140, Width = 100, Height = 32 };
            var exit = new Button { Text = "Thoát", Left = 250, Top = 140, Width = 100, Height = 32, DialogResult = DialogResult.Cancel };

            login.Click += (s, e) => Ui.Try(() =>
            {
                app.Auth.Login(user.Text, password.Text);
                DialogResult = DialogResult.OK;
            });

            Controls.Add(new Label
            {
                Text = "CỬA HÀNG SÁCH", Left = 0, Top = 12, Width = 380, Height = 30,
                TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14f, FontStyle.Bold)
            });
            Controls.Add(new Label { Text = "Tên đăng nhập", Left = 25, Top = 58, AutoSize = true });
            Controls.Add(user);
            Controls.Add(new Label { Text = "Mật khẩu", Left = 25, Top = 98, AutoSize = true });
            Controls.Add(password);
            Controls.Add(login);
            Controls.Add(exit);
            AcceptButton = login;
            CancelButton = exit;
        }
    }

    public class MainForm : Form
    {
        public bool LogoutRequested { get; private set; }

        public MainForm(AppServices app)
        {
            var user = app.Session.CurrentUser;
            Text = "Quản lý cửa hàng sách - " + user.FullName + " (" + RoleName(user.Role) + ")";
            Font = new Font("Segoe UI", 9.5f);
            Size = new Size(1180, 720);
            MinimumSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            // Phân quyền trên giao diện; tầng BLL kiểm tra lại lần nữa
            Add(tabs, app, Permission.ViewBooks, "Sách", () => new BooksView(app));
            Add(tabs, app, Permission.ImportStock, "Nhập kho", () => new ImportView(app));
            Add(tabs, app, Permission.Sell, "Bán hàng", () => new SalesView(app));
            Add(tabs, app, Permission.ViewStock, "Báo cáo", () => new ReportsView(app));
            Add(tabs, app, Permission.ManageUsers, "Người dùng", () => new UsersView(app));
            // Tải lại dữ liệu khi chuyển tab để số lượng, giá luôn mới
            tabs.SelectedIndexChanged += (s, e) => Reload(tabs);
            Load += (s, e) => Reload(tabs);

            var menu = new MenuStrip();
            menu.Items.Add("Đổi mật khẩu", null, (s, e) => ChangePassword(app));
            menu.Items.Add("Đăng xuất", null, (s, e) => { LogoutRequested = true; Close(); });
            Controls.Add(tabs);
            Controls.Add(menu);
            MainMenuStrip = menu;
        }

        private static void Add(TabControl tabs, AppServices app, Permission permission, string title, Func<ViewBase> create)
        {
            if (!app.Session.Can(permission)) return;
            var page = new TabPage(title) { UseVisualStyleBackColor = true };
            page.Controls.Add(create());
            tabs.TabPages.Add(page);
        }

        private static void Reload(TabControl tabs)
        {
            if (tabs.SelectedTab != null) Ui.Try(() => ((ViewBase)tabs.SelectedTab.Controls[0]).Reload());
        }

        private static void ChangePassword(AppServices app)
        {
            var oldBox = new TextBox { UseSystemPasswordChar = true };
            var newBox = new TextBox { UseSystemPasswordChar = true };
            var again = new TextBox { UseSystemPasswordChar = true };
            if (Ui.Dialog("Đổi mật khẩu", () =>
                {
                    if (newBox.Text != again.Text) throw new BusinessException("Mật khẩu nhập lại không khớp.");
                    app.Auth.ChangePassword(oldBox.Text, newBox.Text);
                }, "Mật khẩu cũ", oldBox, "Mật khẩu mới", newBox, "Nhập lại", again))
                Ui.Info("Đã đổi mật khẩu.");
        }

        internal static string RoleName(Role role)
        {
            if (role == Role.Admin) return "Quản trị";
            return role == Role.Warehouse ? "Nhân viên kho" : "Nhân viên bán hàng";
        }
    }

    public abstract class ViewBase : UserControl
    {
        protected readonly AppServices App;

        protected ViewBase(AppServices app)
        {
            App = app;
            Dock = DockStyle.Fill;
        }

        public abstract void Reload();
    }
}
