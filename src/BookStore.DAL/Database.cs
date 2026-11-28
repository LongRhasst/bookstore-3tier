using System.IO;
using System.Text;

namespace BookStore.DAL
{
    /// <summary>Chọn hệ CSDL: SQL Server (theo chuỗi kết nối) hoặc tệp SQLite.</summary>
    public class Database
    {
        private readonly string path;
        private readonly string connectionString;

        private Database(string path, string connectionString)
        {
            this.path = path;
            this.connectionString = connectionString;
        }

        public static Database Sqlite(string path) { return new Database(path, null); }
        public static Database SqlServer(string connectionString) { return new Database(null, connectionString); }

        public bool IsSqlServer { get { return connectionString != null; } }

        public IDb Open()
        {
            if (IsSqlServer) return new SqlServerDb(connectionString);
            return new SqliteDb(path);
        }

        /// <summary>SQLite: tạo CSDL lần đầu từ schema.sql + seed.sql.</summary>
        public void EnsureCreated(string scriptFolder)
        {
            using (var db = new SqliteDb(path))
            {
                if (db.Scalar("SELECT COUNT(*) AS v FROM sqlite_master WHERE type='table' AND name='Users'") > 0) return;
                string schema = File.ReadAllText(Path.Combine(scriptFolder, "schema.sql"), Encoding.UTF8);
                string seed = File.ReadAllText(Path.Combine(scriptFolder, "seed.sql"), Encoding.UTF8);
                db.InTransaction(delegate
                {
                    db.Script(schema);
                    db.Script(seed);
                });
            }
        }

        /// <summary>SQL Server: không tự tạo, chỉ kiểm tra script đã được chạy.</summary>
        public void CheckSqlServer()
        {
            using (var db = Open())
            {
                if (db.Scalar("SELECT COUNT(*) AS v FROM sys.tables WHERE name = 'Users'") == 0)
                    throw new DataException(0, "CSDL chưa có bảng. Hãy chạy file BookStore_SQLServer.sql bằng SSMS trước.");
            }
        }
    }
}
