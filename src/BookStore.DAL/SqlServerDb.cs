using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace BookStore.DAL
{
    /// <summary>Truy cập SQL Server bằng System.Data.SqlClient có sẵn trong .NET Framework.</summary>
    public sealed class SqlServerDb : IDb
    {
        private readonly SqlConnection connection;
        private SqlTransaction transaction;

        public SqlServerDb(string connectionString)
        {
            connection = new SqlConnection(connectionString);
            try { connection.Open(); }
            catch (SqlException ex)
            {
                connection.Dispose();
                throw new DataException(0, "Không kết nối được SQL Server. Kiểm tra chuỗi kết nối trong BookStore.exe.config.\n" + ex.Message);
            }
        }

        public void Dispose() { connection.Dispose(); }

        public int Execute(string sql, params object[] args)
        {
            return Run(sql, args, delegate(SqlCommand c) { return c.ExecuteNonQuery(); });
        }

        public int Insert(string sql, params object[] args)
        {
            return Run(sql + "; SELECT CAST(SCOPE_IDENTITY() AS INT);", args,
                delegate(SqlCommand c) { return Convert.ToInt32(c.ExecuteScalar()); });
        }

        public List<T> Query<T>(string sql, Func<Row, T> map, params object[] args)
        {
            return Run(sql, args, delegate(SqlCommand c)
            {
                var list = new List<T>();
                using (var reader = c.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var row = new Row();
                        for (int i = 0; i < reader.FieldCount; i++)
                            row.Set(reader.GetName(i), reader.IsDBNull(i) ? null : reader.GetValue(i));
                        list.Add(map(row));
                    }
                }
                return list;
            });
        }

        public long Scalar(string sql, params object[] args)
        {
            var list = Query(sql, delegate(Row r) { return r.Long("v"); }, args);
            return list.Count == 0 ? 0 : list[0];
        }

        public void InTransaction(Action action)
        {
            using (var t = connection.BeginTransaction())
            {
                transaction = t;
                try
                {
                    action();
                    t.Commit();
                }
                catch
                {
                    try { t.Rollback(); }
                    catch (InvalidOperationException) { /* máy chủ đã tự hủy, giữ lại lỗi gốc */ }
                    throw;
                }
                finally { transaction = null; }
            }
        }

        private T Run<T>(string sql, object[] args, Func<SqlCommand, T> action)
        {
            try
            {
                using (var command = new SqlCommand(NameParameters(sql), connection, transaction))
                {
                    for (int i = 0; i < args.Length; i++) command.Parameters.Add(Parameter("@p" + i, args[i]));
                    return action(command);
                }
            }
            catch (SqlException ex)
            {
                // 547: khóa ngoại / CHECK; 2601, 2627: trùng giá trị duy nhất
                bool constraint = ex.Number == 547 || ex.Number == 2601 || ex.Number == 2627;
                throw new DataException(constraint ? DataException.Constraint : 0, ex.Message);
            }
        }

        /// <summary>Đổi lần lượt các dấu ? thành @p0, @p1... (câu lệnh không được chứa ? trong chuỗi hằng).</summary>
        public static string NameParameters(string sql)
        {
            var result = new StringBuilder();
            int n = 0;
            foreach (char c in sql)
            {
                if (c == '?') result.Append("@p").Append(n++);
                else result.Append(c);
            }
            return result.ToString();
        }

        private static SqlParameter Parameter(string name, object value)
        {
            if (value == null) return new SqlParameter(name, DBNull.Value);
            if (value is Enum) return new SqlParameter(name, Convert.ToInt32(value));
            var text = value as string;
            if (text != null)
                return new SqlParameter(name, SqlDbType.NVarChar, text.Length > 4000 ? -1 : 4000) { Value = text };
            if (value is DateTime) return new SqlParameter(name, SqlDbType.DateTime2) { Value = value };
            return new SqlParameter(name, value);
        }
    }
}
