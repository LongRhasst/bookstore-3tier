using System;
using System.Drawing;
using System.Windows.Forms;
using BookStore.BLL;
using BookStore.DTO;

namespace BookStore.GUI
{
    public partial class MainForm : Form
    {
        private readonly AppServices app;

        public MainForm()
        {
            InitializeComponent();
            mnuDangNhap.Click += (s, e) => ShowLogin();
            mnuDangXuat.Click += (s, e) => Logout();
            mnuThoat.Click += (s, e) => Close();
            mnuSach.Click += (s, e) => Ui.Try(() => OpenChild("Sách", () => new BooksView(app)));
            mnuTheLoai.Click += (s, e) => Ui.Try(() => OpenChild("Thể loại", () => new CategoriesForm(app)));
            mnuCascade.Click += (s, e) => LayoutMdi(MdiLayout.Cascade);
            mnuTileHorizontal.Click += (s, e) => LayoutMdi(MdiLayout.TileHorizontal);
            mnuTileVertical.Click += (s, e) => LayoutMdi(MdiLayout.TileVertical);
        }

        public MainForm(AppServices app) : this()
        {
            this.app = app;
            // Các chức năng riêng của bookstore nằm trong menu con để giữ ba menu chính của mẫu.
            mnuHeThong.DropDownItems.Insert(2, new ToolStripMenuItem("Đổi mật khẩu", null,
                (s, e) => Ui.Try(() => ChangePassword(app))) { Name = "mnuDoiMatKhau" });
            Add(Permission.ImportStock, "Nhập kho", () => new ImportView(app));
            Add(Permission.Sell, "Bán hàng", () => new SalesView(app));
            Add(Permission.ViewStock, "Báo cáo", () => new ReportsView(app));
            Add(Permission.ManageUsers, "Người dùng", () => new UsersView(app));
            UpdateSession();
            Load += (s, e) => { if (app.Session.CurrentUser == null && !ShowLogin()) Close(); };
        }

        private bool ShowLogin()
        {
            if (app == null) return false;
            if (app.Session.CurrentUser != null) return true;
            using (var login = new LoginForm(app))
            {
                bool loggedIn = login.ShowDialog(this) == DialogResult.OK;
                UpdateSession();
                return loggedIn;
            }
        }

        private void Logout()
        {
            if (app == null || app.Session.CurrentUser == null) return;
            if (!Ui.Confirm("Bạn có chắc muốn đăng xuất?")) return;
            foreach (Form child in MdiChildren) child.Close();
            app.Auth.Logout();
            UpdateSession();
        }

        private void UpdateSession()
        {
            bool loggedIn = app != null && app.Session.CurrentUser != null;
            mnuDangNhap.Enabled = !loggedIn;
            mnuDangXuat.Enabled = loggedIn;
            mnuDanhMuc.Enabled = loggedIn;
            mnuCuaSo.Enabled = loggedIn;
            mnuSach.Visible = loggedIn && app.Session.Can(Permission.ViewBooks);
            mnuTheLoai.Visible = loggedIn && app.Session.Can(Permission.ViewBooks);
            foreach (ToolStripItem item in mnuDanhMuc.DropDownItems)
                if (item.Tag is Permission) item.Visible = loggedIn && app.Session.Can((Permission)item.Tag);
            mnuHeThong.DropDownItems[2].Enabled = loggedIn;
        }

        private void Add(Permission permission, string title, Func<ViewBase> create)
        {
            var item = new ToolStripMenuItem(title) { Tag = permission };
            item.Click += (s, e) => Ui.Try(() => OpenChild(title, () =>
            {
                var view = create();
                var child = new Form { Text = title, ClientSize = new Size(1100, 650), Font = Font };
                child.Controls.Add(view);
                child.Activated += (sender, args) => Ui.Try(view.Reload);
                return child;
            }));
            mnuDanhMuc.DropDownItems.Add(item);
        }

        private void OpenChild(string key, Func<Form> create)
        {
            if (app == null || app.Session.CurrentUser == null) return;
            foreach (Form existing in MdiChildren)
            {
                if ((string)existing.Tag != key) continue;
                if (existing.WindowState == FormWindowState.Minimized) existing.WindowState = FormWindowState.Normal;
                existing.Activate();
                return;
            }
            var child = create();
            child.Tag = key;
            child.MdiParent = this;
            child.Show();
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
}
