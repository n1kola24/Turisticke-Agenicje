using System.Data;
using MySqlConnector;

namespace TuristickaAgencija.DataAccess
{
    /// <summary>
    /// MySQL implementation of database connection - Bridge pattern
    /// </summary>
    public class MySQLDatabaseConnection : IDatabaseConnection
    {
        private MySqlConnection? _connection;
        private bool _disposed = false;

        public string ConnectionString { get; private set; }
        public DatabaseType DatabaseType => DatabaseType.MySQL;
        public bool IsConnected => _connection?.State == ConnectionState.Open;

        public MySQLDatabaseConnection()
        {
            ConnectionString = "Server=127.0.0.1;Port=3306;User=root;Password=root;Database=turisticka_agencija;";
        }

        public MySQLDatabaseConnection(string connectionString)
        {
            ConnectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<IDbConnection> GetConnectionAsync()
        {
            try
            {
                var connection = new MySqlConnection(ConnectionString);
                await connection.OpenAsync();
                return connection;
            }
            catch (MySqlException)
            {
                throw;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open(); // sync open is fine for a quick test
                return true;
            }
            catch (MySqlException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CreateDatabaseIfNotExistsAsync()
        {
            try
            {
                var databaseName = ConnectionString
                    .Split(';')
                    .Select(part => part.Split('='))
                    .Where(pair => pair.Length == 2 && pair[0].Trim().Equals("Database", StringComparison.OrdinalIgnoreCase))
                    .Select(pair => pair[1].Trim())
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(databaseName))
                    return false;

                var connectionStringWithoutDb = string.Join(";", ConnectionString
                    .Split(';')
                    .Where(part => !part.TrimStart().StartsWith("Database=", StringComparison.OrdinalIgnoreCase)));

                using var connection = new MySqlConnection(connectionStringWithoutDb);
                await connection.OpenAsync();

                using var command = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{databaseName}`", connection);
                await command.ExecuteNonQueryAsync();

                return true;
            }
            catch (MySqlException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ExecuteSchemaScriptAsync(string script)
        {
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                await connection.OpenAsync();

                using var command = new MySqlCommand(script, connection);
                await command.ExecuteNonQueryAsync();

                return true;
            }
            catch (MySqlException)
            {
                return false;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _connection?.Dispose();
                _disposed = true;
            }
        }
    }
}
