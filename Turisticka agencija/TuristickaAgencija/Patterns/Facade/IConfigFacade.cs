using System.Threading.Tasks;

namespace TuristickaAgencija.Patterns.Facade
{
    public enum DatabaseKind
    {
        Unknown = 0,
        SQLite  = 1,
        MySQL   = 2
    }

    /// <summary>
    /// Sažetak sadržaja config fajla za prikaz u UI-u.
    /// </summary>
    public sealed class ConfigPreview
    {
        public string AgencyName { get; }
        public string ConnectionString { get; }
        public DatabaseKind DatabaseType { get; }

        public ConfigPreview(string agencyName, string connectionString, DatabaseKind databaseType)
        {
            AgencyName       = agencyName;
            ConnectionString = connectionString;
            DatabaseType     = databaseType;
        }
    }

    /// <summary>
    /// Facade za startup konfiguraciju (fajlovi, preview, test konekcije).
    /// </summary>
    public interface IConfigFacade
    {
        string GetSQLiteConfigPath();
        string GetMySqlConfigPath();

        /// Osigurava da default config fajlovi postoje (idempotentno).
        void EnsureDefaultConfigs();

        /// Čita naziv agencije, connection string i tip baze za dati fajl.
        ConfigPreview? ReadPreview(string configPath);

        /// Testira konekciju na osnovu connection stringa.
        Task<bool> TestConnectionAsync(string connectionString);

        /// Kreira config fajl. Vraća punu putanju do fajla.
        string CreateConfigFile(string fileName, string agencyName, string connectionString, bool overwrite = false);
    }
}
