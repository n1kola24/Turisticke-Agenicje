using TuristickaAgencija.DataAccess;

namespace TuristickaAgencija.Patterns
{
    /// <summary>
    /// Thread-Safe Lazy Singleton pattern za database konekcije
    /// Osigurava da postoji samo jedna instanca po tipu baze
    /// </summary>
    public sealed class DatabaseSingleton
    {
        private static readonly object _lock = new object();
        private static volatile Dictionary<DatabaseType, IDatabaseConnection>? _instances;
        private static Dictionary<DatabaseType, IDatabaseConnection> Instances
        {
            get
            {
                if (_instances == null)
                {
                    lock (_lock)
                    {
                        if (_instances == null)
                            _instances = new Dictionary<DatabaseType, IDatabaseConnection>();
                    }
                }
                return _instances;
            }
        }

        /// <summary>
        /// Thread-safe dobijanje instance database konekcije
        /// </summary>
        /// <param name="connectionString">Connection string za bazu</param>
        /// <returns>Singleton instanca database konekcije</returns>
        public static IDatabaseConnection GetInstance(string connectionString)
        {
            DatabaseType dbType = DetectDatabaseType(connectionString);
            
            if (!Instances.ContainsKey(dbType))
            {
                lock (_lock)
                {
                    if (!Instances.ContainsKey(dbType))
                    {
                        IDatabaseConnection connection = dbType switch
                        {
                            DatabaseType.SQLite => new SQLiteDatabaseConnection(connectionString),
                            DatabaseType.MySQL => new MySQLDatabaseConnection(connectionString),
                            _ => throw new NotSupportedException($"Database type {dbType} is not supported")
                        };
                        
                        Instances[dbType] = connection;
                        Console.WriteLine($"🔧 Created new {dbType} database singleton instance");
                    }
                }
            }
            else
            {
                Console.WriteLine($"♻️ Reusing existing {dbType} database singleton instance");
            }

            return Instances[dbType];
        }

        /// <summary>
        /// Lazy thread-safe dobijanje instance sa lazy inicijalizacijom
        /// </summary>
        /// <param name="connectionString">Connection string za bazu</param>
        /// <returns>Lazy wrapper oko singleton instance</returns>
        public static Lazy<IDatabaseConnection> GetLazyInstance(string connectionString)
        {
            return new Lazy<IDatabaseConnection>(() => GetInstance(connectionString), 
                                                 LazyThreadSafetyMode.ExecutionAndPublication);
        }

        /// <summary>
        /// Resetuje sve singleton instance (korisno za testiranje)
        /// </summary>
        public static void Reset()
        {
            lock (_lock)
            {
                if (_instances != null)
                {
                    foreach (var connection in _instances.Values)
                    {
                        connection?.Dispose();
                    }
                    _instances.Clear();
                }
                Console.WriteLine("🔄 Database singletons reset");
            }
        }

        /// <summary>
        /// Proverava da li instanca postoji za određeni tip baze
        /// </summary>
        public static bool HasInstance(DatabaseType dbType)
        {
            return Instances.ContainsKey(dbType);
        }

        /// <summary>
        /// Dobija sve aktivne instance
        /// </summary>
        public static IReadOnlyDictionary<DatabaseType, IDatabaseConnection> GetAllInstances()
        {
            return Instances.AsReadOnly();
        }

        /// <summary>
        /// Detektuje tip baze na osnovu connection string-a
        /// </summary>
        public static DatabaseType DetectDatabaseType(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty", nameof(connectionString));

            string lowerConnectionString = connectionString.ToLowerInvariant();

            if (lowerConnectionString.Contains("data source") && 
                (lowerConnectionString.Contains(".db") || lowerConnectionString.Contains("sqlite")))
            {
                return DatabaseType.SQLite;
            }
            else if (lowerConnectionString.Contains("server") || 
                     lowerConnectionString.Contains("host") || 
                     lowerConnectionString.Contains("mysql"))
            {
                return DatabaseType.MySQL;
            }
            else
            {
                throw new NotSupportedException($"Cannot detect database type from connection string: {connectionString}");
            }
        }

        // Private constructor to prevent instantiation
        private DatabaseSingleton() { }
    }

    /// <summary>
    /// Enhanced Database Service interface
    /// </summary>
    public interface IDatabaseService : IDisposable
    {
        IDatabaseConnection Connection { get; }
        DatabaseType DatabaseType { get; }
        bool IsConnected { get; }
        Task<bool> TestConnectionAsync();
        void Initialize();
    }

    /// <summary>
    /// Generic Database Service implementacija
    /// </summary>
    public class DatabaseService : IDatabaseService
    {
        private readonly Lazy<IDatabaseConnection> _lazyConnection;
        
        public IDatabaseConnection Connection => _lazyConnection.Value;
        public DatabaseType DatabaseType { get; private set; }
        public bool IsConnected => Connection.IsConnected;

        public DatabaseService(string connectionString)
        {
            DatabaseType = DatabaseSingleton.DetectDatabaseType(connectionString);
            _lazyConnection = DatabaseSingleton.GetLazyInstance(connectionString);
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                return await Connection.TestConnectionAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Database connection test failed: {ex.Message}");
                return false;
            }
        }

        public void Initialize()
        {
            try
            {
                var connection = Connection; // Trigger lazy initialization
                Console.WriteLine($"✅ Database service initialized for {DatabaseType}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Database service initialization failed: {ex.Message}");
                throw;
            }
        }

        public void Dispose()
        {
            // Singleton instances are managed by DatabaseSingleton
            // No direct disposal needed here
        }
    }

    /// <summary>
    /// Factory za kreiranje Database Service-a
    /// </summary>
    public static class DatabaseServiceFactory
    {
        /// <summary>
        /// Kreira database service na osnovu connection string-a
        /// </summary>
        /// <param name="connectionString">Connection string</param>
        /// <returns>Database service instance</returns>
        public static IDatabaseService CreateDatabaseService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty", nameof(connectionString));

            try
            {
                var service = new DatabaseService(connectionString);
                service.Initialize();
                return service;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to create database service: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Kreira database service sa lazy inicijalizacijom
        /// </summary>
        /// <param name="connectionString">Connection string</param>
        /// <returns>Lazy database service instance</returns>
        public static Lazy<IDatabaseService> CreateLazyDatabaseService(string connectionString)
        {
            return new Lazy<IDatabaseService>(() => CreateDatabaseService(connectionString),
                                              LazyThreadSafetyMode.ExecutionAndPublication);
        }
    }
}
