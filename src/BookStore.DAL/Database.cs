using System.IO;
using System.Text;

namespace BookStore.DAL
{
    /// <summary>Vị trí tệp CSDL và khởi tạo lần đầu từ schema.sql + seed.sql.</summary>
    public class Database
    {
        private readonly string path;

        public Database(string path) { this.path = path; }

        public SqliteDb Open() { return new SqliteDb(path); }

        public void EnsureCreated(string scriptFolder)
        {
            using (var db = Open())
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
    }
}
