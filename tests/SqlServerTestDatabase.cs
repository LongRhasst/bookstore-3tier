using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace BookStore.Tests
{
    internal sealed class SqlServerTestDatabase : IDisposable
    {
        private readonly string serverConnectionString;
        private readonly string databaseName;
        private bool created;

        public string ConnectionString { get; private set; }

        private SqlServerTestDatabase(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            serverConnectionString = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master"
            }.ConnectionString;
            databaseName = "BookStoreTest_" + Guid.NewGuid().ToString("N");
            builder.InitialCatalog = databaseName;
            ConnectionString = builder.ConnectionString;
        }

        public static SqlServerTestDatabase Create(string scriptPath)
        {
            string connectionString = Environment.GetEnvironmentVariable("BOOKSTORE_TEST_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Set BOOKSTORE_TEST_CONNECTION_STRING to a SQL Server master connection for isolated tests.");

            var database = new SqlServerTestDatabase(connectionString);
            try
            {
                database.Initialize(scriptPath);
                return database;
            }
            catch
            {
                database.Dispose();
                throw;
            }
        }

        private void Initialize(string scriptPath)
        {
            using (var connection = new SqlConnection(serverConnectionString))
            using (var command = connection.CreateCommand())
            {
                connection.Open();
                command.CommandText = "CREATE DATABASE [" + databaseName + "]";
                command.ExecuteNonQuery();
                created = true;
            }

            string script = File.ReadAllText(scriptPath).Replace("BookStoreDB", databaseName);
            string[] batches = Regex.Split(script, @"(?im)^\s*GO\s*(?:--.*)?$");
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                foreach (string batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch)) continue;
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = batch;
                        command.CommandTimeout = 60;
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        public void Dispose()
        {
            if (!created) return;
            using (var connection = new SqlConnection(serverConnectionString))
            using (var command = connection.CreateCommand())
            {
                connection.Open();
                command.CommandText = "ALTER DATABASE [" + databaseName + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [" + databaseName + "]";
                command.ExecuteNonQuery();
            }
            created = false;
        }
    }
}
