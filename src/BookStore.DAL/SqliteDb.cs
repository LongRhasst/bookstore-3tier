using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace BookStore.DAL
{
    public class DataException : Exception
    {
        public int Code { get; private set; }
        public const int Constraint = 19;
        public DataException(int code, string message) : base(message) { Code = code; }
        public bool IsConstraintViolation { get { return (Code & 0xFF) == Constraint; } }
    }

    /// <summary>Phần chung của hai hệ CSDL. Câu lệnh dùng dấu ? cho tham số theo vị trí.</summary>
    public interface IDb : IDisposable
    {
        int Execute(string sql, params object[] args);
        int Insert(string sql, params object[] args);
        List<T> Query<T>(string sql, Func<Row, T> map, params object[] args);
        long Scalar(string sql, params object[] args);
        void InTransaction(Action action);
    }

    /// <summary>Một dòng kết quả truy vấn.</summary>
    public class Row
    {
        private readonly Dictionary<string, object> values =
            new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

        internal void Set(string name, object value) { values[name] = value; }
        public string Text(string name) { return Convert.ToString(values[name], CultureInfo.InvariantCulture); }
        public long Long(string name) { return Convert.ToInt64(values[name] ?? 0L, CultureInfo.InvariantCulture); }
        public int Int(string name) { return (int)Long(name); }
        public DateTime Date(string name)
        {
            // SQL Server trả về DateTime, SQLite trả về chuỗi
            if (values[name] is DateTime) return (DateTime)values[name];
            return DateTime.ParseExact(Text(name), SqliteDb.DateFormat, CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// Lớp truy cập SQLite tối giản, gọi thẳng thư viện winsqlite3.dll có sẵn trong Windows 10/11
    /// nên không cần cài thêm gói nào. Tham số truyền theo vị trí (dấu ?).
    /// </summary>
    public sealed class SqliteDb : IDb
    {
        public const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        private const string Dll = "winsqlite3.dll";
        private const int OK = 0, ROW = 100, DONE = 101;
        private static readonly IntPtr Transient = new IntPtr(-1);

        [DllImport(Dll)] private static extern int sqlite3_open(byte[] filename, out IntPtr db);
        [DllImport(Dll)] private static extern int sqlite3_close(IntPtr db);
        [DllImport(Dll)] private static extern int sqlite3_busy_timeout(IntPtr db, int ms);
        [DllImport(Dll)] private static extern IntPtr sqlite3_errmsg(IntPtr db);
        [DllImport(Dll)] private static extern int sqlite3_extended_errcode(IntPtr db);
        [DllImport(Dll)] private static extern int sqlite3_exec(IntPtr db, byte[] sql, IntPtr callback, IntPtr arg, IntPtr errmsg);
        [DllImport(Dll)] private static extern int sqlite3_prepare_v2(IntPtr db, byte[] sql, int bytes, out IntPtr stmt, IntPtr tail);
        [DllImport(Dll)] private static extern int sqlite3_bind_null(IntPtr stmt, int index);
        [DllImport(Dll)] private static extern int sqlite3_bind_int64(IntPtr stmt, int index, long value);
        [DllImport(Dll)] private static extern int sqlite3_bind_text(IntPtr stmt, int index, byte[] value, int bytes, IntPtr destructor);
        [DllImport(Dll)] private static extern int sqlite3_step(IntPtr stmt);
        [DllImport(Dll)] private static extern int sqlite3_finalize(IntPtr stmt);
        [DllImport(Dll)] private static extern int sqlite3_column_count(IntPtr stmt);
        [DllImport(Dll)] private static extern IntPtr sqlite3_column_name(IntPtr stmt, int column);
        [DllImport(Dll)] private static extern int sqlite3_column_type(IntPtr stmt, int column);
        [DllImport(Dll)] private static extern long sqlite3_column_int64(IntPtr stmt, int column);
        [DllImport(Dll)] private static extern IntPtr sqlite3_column_text(IntPtr stmt, int column);
        [DllImport(Dll)] private static extern int sqlite3_column_bytes(IntPtr stmt, int column);
        [DllImport(Dll)] private static extern int sqlite3_changes(IntPtr db);
        [DllImport(Dll)] private static extern long sqlite3_last_insert_rowid(IntPtr db);

        private IntPtr db;

        public SqliteDb(string path)
        {
            int rc = sqlite3_open(Utf8(path), out db);
            if (rc != OK)
            {
                sqlite3_close(db);
                db = IntPtr.Zero;
                throw new DataException(rc, "Không mở được cơ sở dữ liệu: " + path);
            }
            sqlite3_busy_timeout(db, 5000);
            Script("PRAGMA foreign_keys = ON;");
        }

        public void Dispose()
        {
            if (db != IntPtr.Zero) sqlite3_close(db);
            db = IntPtr.Zero;
        }

        /// <summary>Chạy một script gồm nhiều câu lệnh.</summary>
        public void Script(string sql)
        {
            if (sqlite3_exec(db, Utf8(sql), IntPtr.Zero, IntPtr.Zero, IntPtr.Zero) != OK) throw Error();
        }

        /// <summary>Chạy INSERT/UPDATE/DELETE, trả về số dòng bị ảnh hưởng.</summary>
        public int Execute(string sql, params object[] args)
        {
            Run(sql, args, null);
            return sqlite3_changes(db);
        }

        public int Insert(string sql, params object[] args)
        {
            Run(sql, args, null);
            return (int)sqlite3_last_insert_rowid(db);
        }

        public List<T> Query<T>(string sql, Func<Row, T> map, params object[] args)
        {
            var list = new List<T>();
            Run(sql, args, delegate(Row row) { list.Add(map(row)); });
            return list;
        }

        public long Scalar(string sql, params object[] args)
        {
            var list = Query(sql, delegate(Row r) { return r.Long("v"); }, args);
            return list.Count == 0 ? 0 : list[0];
        }

        /// <summary>Thực hiện trong một giao dịch: lỗi ở bất kỳ bước nào thì hoàn tác toàn bộ.</summary>
        public void InTransaction(Action action)
        {
            Script("BEGIN IMMEDIATE");
            try
            {
                action();
                Script("COMMIT");
            }
            catch
            {
                try { Script("ROLLBACK"); }
                catch (DataException) { /* giao dịch đã tự hủy, giữ lại lỗi gốc */ }
                throw;
            }
        }

        private void Run(string sql, object[] args, Action<Row> onRow)
        {
            IntPtr stmt;
            if (sqlite3_prepare_v2(db, Utf8(sql), -1, out stmt, IntPtr.Zero) != OK) throw Error();
            try
            {
                for (int i = 0; i < args.Length; i++) Bind(stmt, i + 1, args[i]);
                int rc;
                while ((rc = sqlite3_step(stmt)) == ROW)
                {
                    if (onRow != null) onRow(ReadRow(stmt));
                }
                if (rc != DONE) throw Error();
            }
            finally { sqlite3_finalize(stmt); }
        }

        private void Bind(IntPtr stmt, int index, object value)
        {
            int rc;
            if (value == null) rc = sqlite3_bind_null(stmt, index);
            else if (value is int || value is long || value is bool || value is Enum)
                rc = sqlite3_bind_int64(stmt, index, Convert.ToInt64(value));
            else
            {
                string text = value is DateTime
                    ? ((DateTime)value).ToString(DateFormat, CultureInfo.InvariantCulture)
                    : value.ToString();
                byte[] bytes = Encoding.UTF8.GetBytes(text + "\0");
                rc = sqlite3_bind_text(stmt, index, bytes, bytes.Length - 1, Transient);
            }
            if (rc != OK) throw Error();
        }

        private static Row ReadRow(IntPtr stmt)
        {
            var row = new Row();
            int count = sqlite3_column_count(stmt);
            for (int i = 0; i < count; i++)
            {
                int type = sqlite3_column_type(stmt, i);
                object value = null;
                if (type == 1) value = sqlite3_column_int64(stmt, i);
                else if (type != 5)
                {
                    IntPtr p = sqlite3_column_text(stmt, i);
                    value = FromUtf8(p, sqlite3_column_bytes(stmt, i));
                }
                IntPtr name = sqlite3_column_name(stmt, i);
                row.Set(FromUtf8(name, Length(name)), value);
            }
            return row;
        }

        private DataException Error()
        {
            IntPtr p = sqlite3_errmsg(db);
            return new DataException(sqlite3_extended_errcode(db), FromUtf8(p, Length(p)));
        }

        private static byte[] Utf8(string s) { return Encoding.UTF8.GetBytes(s + "\0"); }

        private static int Length(IntPtr p)
        {
            int n = 0;
            while (Marshal.ReadByte(p, n) != 0) n++;
            return n;
        }

        private static string FromUtf8(IntPtr p, int length)
        {
            if (p == IntPtr.Zero) return "";
            var buffer = new byte[length];
            Marshal.Copy(p, buffer, 0, length);
            return Encoding.UTF8.GetString(buffer);
        }
    }
}
