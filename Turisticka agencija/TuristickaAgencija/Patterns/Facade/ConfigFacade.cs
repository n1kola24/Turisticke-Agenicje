using System;
using System.IO;
using System.Threading.Tasks;
using TuristickaAgencija.Patterns;

namespace TuristickaAgencija.Patterns.Facade
{
    /// <summary>
    /// Implementacija startup/config facade-a.
    /// </summary>
    public class ConfigFacade : IConfigFacade
    {
        private readonly string _baseDir;

        public ConfigFacade(string? baseDirectory = null)
        {
            _baseDir = string.IsNullOrWhiteSpace(baseDirectory)
                ? Directory.GetCurrentDirectory()
                : baseDirectory!;
        }

        public string GetSQLiteConfigPath() => Path.Combine(_baseDir, "config.txt");
        public string GetMySqlConfigPath()  => Path.Combine(_baseDir, "config_mysql.txt");

        public void EnsureDefaultConfigs()
        {
            AddDefaultIfMissing(GetSQLiteConfigPath(),
                "Turistička Agencija",
                "Data Source=agencija.db;");

            AddDefaultIfMissing(GetMySqlConfigPath(),
                "Turistička Agencija (MySQL)",
                "Server=localhost;Database=turisticka_agencija;Uid=root;Pwd=;");
        }

        public ConfigPreview? ReadPreview(string configPath)
        {
            if (string.IsNullOrWhiteSpace(configPath) || !File.Exists(configPath))
                return null;

            var lines = File.ReadAllLines(configPath);
            if (lines.Length < 2) return null;

            var agency = lines[0]?.Trim() ?? string.Empty;
            var cs     = lines[1]?.Trim() ?? string.Empty;

            return new ConfigPreview(agency, cs, DetectDbKind(cs));
        }

        public async Task<bool> TestConnectionAsync(string connectionString)
        {
            var svc = DatabaseServiceFactory.CreateDatabaseService(connectionString);
            return await svc.TestConnectionAsync().ConfigureAwait(false);
        }

        public string CreateConfigFile(string fileName, string agencyName, string connectionString, bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Ime fajla je obavezno.", nameof(fileName));
            if (string.IsNullOrWhiteSpace(agencyName))
                throw new ArgumentException("Naziv agencije je obavezan.", nameof(agencyName));
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string je obavezan.", nameof(connectionString));

            // dodaj .txt i sanitarizuj naziv
            var name = fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                ? fileName
                : fileName + ".txt";

            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            var fullPath = Path.Combine(_baseDir, name);

            if (File.Exists(fullPath) && !overwrite)
                throw new IOException($"Fajl '{name}' već postoji.");

            File.WriteAllText(fullPath, $"{agencyName.Trim()}{Environment.NewLine}{connectionString.Trim()}");
            return fullPath;
        }

        // -------- helpers --------
        private void AddDefaultIfMissing(string path, string agencyName, string cs)
        {
            if (File.Exists(path)) return;

            try
            {
                File.WriteAllText(path, $"{agencyName}{Environment.NewLine}{cs}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error creating default config '{path}': {ex.Message}");
            }
        }

        private static DatabaseKind DetectDbKind(string cs)
        {
            var lower = (cs ?? string.Empty).ToLowerInvariant();
            if (lower.Contains("data source") && (lower.Contains(".db") || lower.Contains("sqlite")))
                return DatabaseKind.SQLite;

            if (lower.Contains("server") || lower.Contains("host") || lower.Contains("mysql"))
                return DatabaseKind.MySQL;

            return DatabaseKind.Unknown;
        }
    }
}
