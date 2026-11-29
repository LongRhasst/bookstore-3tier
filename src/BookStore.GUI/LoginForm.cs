using System;
using System.Windows.Forms;
using BookStore.BLL;

namespace BookStore.GUI
{
    public partial class LoginForm : Form
    {
        private readonly AppServices app;

        // Constructor không truy cập CSDL để Visual Studio mở được View Designer.
        public LoginForm()
        {
            InitializeComponent();
            btnDangNhap.Click += BtnDangNhap_Click;
            btnThoat.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        public LoginForm(AppServices app) : this()
        {
            this.app = app;
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            if (app == null) return;
            Ui.Try(() =>
            {
                app.Auth.Login(txtTenDangNhap.Text, txtMatKhau.Text);
                DialogResult = DialogResult.OK;
            });
        }
    }
}
