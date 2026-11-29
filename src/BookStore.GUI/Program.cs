using System;
using System.Configuration;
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
                using (var main = new MainForm(CreateServices()))
                    Application.Run(main);
            }
            catch (Exception ex) { Ui.ShowError(ex); }
        }

        /// <summary>Ứng dụng yêu cầu SQL Server đã được khởi tạo bằng BookStore_SQLServer.sql.</summary>
        private static AppServices CreateServices()
        {
            var setting = ConfigurationManager.ConnectionStrings["BookStore"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                throw new InvalidOperationException("Thiếu chuỗi kết nối SQL Server 'BookStore' trong BookStore.exe.config.");
            return AppServices.ForSqlServer(setting.ConnectionString);
        }
    }
}
