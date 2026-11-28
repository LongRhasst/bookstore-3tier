using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;
using BookStore.BLL;

namespace BookStore.GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => Ui.ShowError(e.Exception);
            try
            {
                var app = CreateServices();
                while (true)
                {
                    using (var login = new LoginForm(app))
                        if (login.ShowDialog() != DialogResult.OK) return;
                    using (var main = new MainForm(app))
                    {
                        Application.Run(main);
                        if (!main.LogoutRequested) return;
                    }
                    app.Auth.Logout();
                }
            }
            catch (Exception ex) { Ui.ShowError(ex); }
        }

        /// <summary>Có chuỗi kết nối "BookStore" thì dùng SQL Server, để trống thì dùng SQLite.</summary>
        private static AppServices CreateServices()
        {
            var setting = ConfigurationManager.ConnectionStrings["BookStore"];
            if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                return AppServices.ForSqlServer(setting.ConnectionString);
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            return AppServices.ForSqlite(Path.Combine(dir, "bookstore.db"), Path.Combine(dir, "sql"));
        }
    }
}
