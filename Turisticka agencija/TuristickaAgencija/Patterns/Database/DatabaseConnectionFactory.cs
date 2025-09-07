using TuristickaAgencija.DataAccess;

namespace TuristickaAgencija.Patterns
{
    public static class DatabaseConnectionFactory
    {
        public static IDatabaseConnection CreateConnection(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty", nameof(connectionString));

            // Detektuj tip baze na osnovu connection stringa
            var lowerConnectionString = connectionString.ToLowerInvariant();

            if (lowerConnectionString.Contains("data source") && 
                (lowerConnectionString.Contains(".db") || lowerConnectionString.Contains(".sqlite")))
            {
                return new SQLiteDatabaseConnection(connectionString);
            }
            else if (lowerConnectionString.Contains("server=") || lowerConnectionString.Contains("host="))
            {
                return new MySQLDatabaseConnection(connectionString);
            }
            
            // Default to SQLite if type cannot be determined
            return new SQLiteDatabaseConnection(connectionString);
        }

        public static IDatabaseConnection CreateConnection(string connectionString, DatabaseType databaseType)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty", nameof(connectionString));

            return databaseType switch
            {
                DatabaseType.SQLite => new SQLiteDatabaseConnection(connectionString),
                DatabaseType.MySQL => new MySQLDatabaseConnection(connectionString),
                _ => throw new NotSupportedException($"Database type {databaseType} is not supported")
            };
        }

        public static IEnumerable<DatabaseType> GetSupportedDatabaseTypes()
        {
            return new[] { DatabaseType.SQLite, DatabaseType.MySQL };
        }
    }
}
