namespace BookStore.DAL
{
    /// <summary>Kết nối SQL Server đã được tạo bằng BookStore_SQLServer.sql.</summary>
    public class Database
    {
        private readonly string connectionString;

        private Database(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public static Database SqlServer(string connectionString) { return new Database(connectionString); }

        public IDb Open() { return new SqlServerDb(connectionString); }

        public void CheckSqlServer()
        {
            using (var db = Open())
            {
                if (db.Scalar("SELECT COUNT(*) AS v FROM sys.tables WHERE name = 'NguoiDung'") == 0)
                    throw new DataException(0, "CSDL chưa có bảng. Hãy chạy file BookStore_SQLServer.sql bằng SSMS trước.");
            }
        }
    }
}
