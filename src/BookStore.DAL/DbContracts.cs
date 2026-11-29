using System;
using System.Collections.Generic;
using System.Globalization;

namespace BookStore.DAL
{
    public class DataException : Exception
    {
        public int Code { get; private set; }
        public const int Constraint = 19;
        public DataException(int code, string message) : base(message) { Code = code; }
        public bool IsConstraintViolation { get { return (Code & 0xFF) == Constraint; } }
    }

    public interface IDb : IDisposable
    {
        int Execute(string sql, params object[] args);
        int Insert(string sql, params object[] args);
        List<T> Query<T>(string sql, Func<Row, T> map, params object[] args);
        long Scalar(string sql, params object[] args);
        void InTransaction(Action action);
    }

    public class Row
    {
        private readonly Dictionary<string, object> values =
            new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

        internal void Set(string name, object value) { values[name] = value; }
        public string Text(string name) { return Convert.ToString(values[name], CultureInfo.InvariantCulture); }
        public long Long(string name) { return Convert.ToInt64(values[name] ?? 0L, CultureInfo.InvariantCulture); }
        public int Int(string name) { return (int)Long(name); }
        public DateTime Date(string name) { return Convert.ToDateTime(values[name], CultureInfo.InvariantCulture); }
    }
}
