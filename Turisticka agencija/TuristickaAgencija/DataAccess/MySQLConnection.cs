using System.Data;
using MySqlConnector; // Updated namespace
using System.Diagnostics;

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
            Debug.WriteLine("🔧 Initializing MySQLDatabaseConnection with default connection string.");
            ConnectionString = "Server=127.0.0.1;Port=3306;User=root;Password=root;Database=turisticka_agencija;";
        }

        public MySQLDatabaseConnection(string connectionString)
        {
            Debug.WriteLine("🔧 Initializing MySQLDatabaseConnection with provided connection string.");
            ConnectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<IDbConnection> GetConnectionAsync()
        {
            Debug.WriteLine("🔍 Entering GetConnectionAsync...");
            try
            {
                if (_connection == null)
                {
                    Debug.WriteLine("➡️ Creating new MySqlConnection instance.");
                    _connection = new MySqlConnection(ConnectionString);
                }

                if (_connection.State == ConnectionState.Closed)
                {
                    Debug.WriteLine("➡️ Connection state is closed. Attempting to open connection...");
                    await _connection.OpenAsync();
                    Debug.WriteLine("✅ Connection opened successfully.");
                }
                else
                {
                    Debug.WriteLine($"ℹ️ Connection state is {_connection.State}. No need to open.");
                }

                return _connection;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine($"❌ MySQL Error in GetConnectionAsync: {ex.Number} - {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ General Error in GetConnectionAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            Debug.WriteLine("🔍 Entering TestConnectionAsync...");
            try
            {
                Debug.WriteLine("➡️ Creating new MySqlConnection instance for testing.");
                using var connection = new MySqlConnection(ConnectionString);
                Debug.WriteLine(ConnectionString);
                Debug.WriteLine("➡️ About to call OpenAsync...");
                //await connection.OpenAsync();
                connection.Open();
                Debug.WriteLine("✅ OpenAsync finished! Connection successful.");

                return true;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine($"❌ MySQL Error in TestConnectionAsync: {ex.Number} - {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ General Error in TestConnectionAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CreateDatabaseIfNotExistsAsync()
        {
            Debug.WriteLine("🔍 Entering CreateDatabaseIfNotExistsAsync...");
            try
            {
                // Extract the database name manually from the connection string
                var databaseName = ConnectionString
                    .Split(';')
                    .Select(part => part.Split('='))
                    .Where(pair => pair.Length == 2 && pair[0].Trim().Equals("Database", StringComparison.OrdinalIgnoreCase))
                    .Select(pair => pair[1].Trim())
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(databaseName))
                {
                    Debug.WriteLine("⚠️ Database name is empty. Exiting CreateDatabaseIfNotExistsAsync.");
                    return false;
                }

                Debug.WriteLine($"➡️ Extracted database name: {databaseName}");

                // Remove the database part from the connection string manually
                var connectionStringWithoutDb = string.Join(";", ConnectionString
                    .Split(';')
                    .Where(part => !part.TrimStart().StartsWith("Database=", StringComparison.OrdinalIgnoreCase)));

                Debug.WriteLine("➡️ Creating connection without database specified.");
                using var connection = new MySqlConnection(connectionStringWithoutDb);
                await connection.OpenAsync();
                Debug.WriteLine("✅ Connection opened successfully for database creation.");

                using var command = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{databaseName}`", connection);
                await command.ExecuteNonQueryAsync();
                Debug.WriteLine($"✅ Database `{databaseName}` created or already exists.");

                return true;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine($"❌ MySQL Error in CreateDatabaseIfNotExistsAsync: {ex.Number} - {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ General Error in CreateDatabaseIfNotExistsAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ExecuteSchemaScriptAsync(string script)
        {
            Debug.WriteLine("🔍 Entering ExecuteSchemaScriptAsync...");
            try
            {
                Debug.WriteLine("➡️ Creating new MySqlConnection instance for schema execution.");
                using var connection = new MySqlConnection(ConnectionString);
                await connection.OpenAsync();
                Debug.WriteLine("✅ Connection opened successfully for schema execution.");

                using var command = new MySqlCommand(script, connection);
                Debug.WriteLine("➡️ Executing schema script...");
                await command.ExecuteNonQueryAsync();
                Debug.WriteLine("✅ Schema script executed successfully.");

                return true;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine($"❌ MySQL Error in ExecuteSchemaScriptAsync: {ex.Number} - {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ General Error in ExecuteSchemaScriptAsync: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            Debug.WriteLine("🔍 Entering Dispose...");
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                Debug.WriteLine("➡️ Disposing MySqlConnection...");
                _connection?.Dispose();
                _disposed = true;
                Debug.WriteLine("✅ MySqlConnection disposed.");
            }
        }
    }
}
