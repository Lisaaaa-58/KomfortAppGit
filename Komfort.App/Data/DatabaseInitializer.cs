using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace Komfort.App.Data
{
    /// <summary>
    /// Находит доступный SQL Server, при необходимости создаёт базу и загружает в неё данные,
    /// чтобы приложение работало сразу после запуска из Visual Studio.
    /// </summary>
    public static class DatabaseInitializer
    {
        private const string DefaultDatabaseName = "Komfort";
        private const string TablesScriptResourceName = "komfort_tables.sql";
        private const int LocalDbTimeoutSeconds = 30;
        private const int OtherServerTimeoutSeconds = 4;

        private static readonly string[] FallbackServers =
        {
            @"(localdb)\MSSQLLocalDB",
            "localhost",
            @".\SQLEXPRESS",
            @"localhost\SQLEXPRESS",
            @"(localdb)\ProjectModels",
            @"(localdb)\v11.0"
        };

        /// <summary>Возвращает рабочую строку подключения к готовой базе.</summary>
        public static string PrepareDatabase(string configuredConnectionString)
        {
            var configured = new SqlConnectionStringBuilder(configuredConnectionString);
            string databaseName = string.IsNullOrWhiteSpace(configured.InitialCatalog)
                ? DefaultDatabaseName
                : configured.InitialCatalog;

            var servers = new List<string>();
            if (!string.IsNullOrWhiteSpace(configured.DataSource))
            {
                servers.Add(configured.DataSource);
            }
            servers.AddRange(FallbackServers);

            var errors = new List<string>();
            foreach (string server in servers.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var builder = new SqlConnectionStringBuilder(configuredConnectionString)
                {
                    DataSource = server,
                    InitialCatalog = "master",
                    ConnectTimeout = IsLocalDb(server) ? LocalDbTimeoutSeconds : OtherServerTimeoutSeconds
                };
                try
                {
                    using (var connection = new SqlConnection(builder.ConnectionString))
                    {
                        connection.Open();
                        EnsureDatabase(connection, databaseName);
                    }
                    builder.InitialCatalog = databaseName;
                    builder.ConnectTimeout = 15;
                    return builder.ConnectionString;
                }
                catch (SqlException error)
                {
                    errors.Add($"{server}: {error.Message}");
                }
            }

            throw new InvalidOperationException(
                "Не удалось подключиться ни к одному SQL Server на этом компьютере.\n" +
                "Установите SQL Server Express или LocalDB (входит в Visual Studio, компонент «Хранилище и обработка данных») " +
                "либо укажите свой сервер в appsettings.json.\n\nПопытки подключения:\n" +
                string.Join("\n", errors));
        }

        private static bool IsLocalDb(string server)
        {
            return server.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase);
        }

        private static void EnsureDatabase(SqlConnection masterConnection, string databaseName)
        {
            using (var existsCommand = new SqlCommand("SELECT DB_ID(@name)", masterConnection))
            {
                existsCommand.Parameters.AddWithValue("@name", databaseName);
                object databaseId = existsCommand.ExecuteScalar();
                if (databaseId == null || databaseId == DBNull.Value)
                {
                    string safeName = databaseName.Replace("]", "]]");
                    using (var createCommand = new SqlCommand($"CREATE DATABASE [{safeName}]", masterConnection))
                    {
                        createCommand.ExecuteNonQuery();
                    }
                }
            }

            masterConnection.ChangeDatabase(databaseName);
            if (!TablesExist(masterConnection))
            {
                RunTablesScript(masterConnection);
            }
        }

        private static bool TablesExist(SqlConnection connection)
        {
            const string query = "SELECT OBJECT_ID(N'dbo.product_workshop', N'U')";
            using (var command = new SqlCommand(query, connection))
            {
                object tableId = command.ExecuteScalar();
                return tableId != null && tableId != DBNull.Value;
            }
        }

        private static void RunTablesScript(SqlConnection connection)
        {
            string script = ReadEmbeddedScript();
            // Пакеты команд разделены строкой GO — её понимает только SSMS, не сам сервер
            string[] batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            // Транзакция: при сбое не остаётся наполовину созданной базы
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                foreach (string batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch))
                    {
                        continue;
                    }
                    using (var command = new SqlCommand(batch, connection, transaction))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
            }
        }

        private static string ReadEmbeddedScript()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream(TablesScriptResourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException("В приложение не встроен скрипт komfort_tables.sql.");
                }
                using (var reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
