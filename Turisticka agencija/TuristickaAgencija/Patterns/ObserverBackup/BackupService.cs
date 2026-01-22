using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic; // add

namespace TuristickaAgencija.Patterns.ObserverBackup
{
    public class BackupService : IObserver, IDisposable
    {
        private readonly BackupConfig _cfg;
        private readonly string _connectionString;

        // <<< VAŽNO: eksplicitno System.Threading.Timer
        private System.Threading.Timer? _timer;

        public BackupService(BackupConfig cfg, string connectionString)
        {
            _cfg = cfg;
            _connectionString = connectionString;

            Directory.CreateDirectory(_cfg.BackupDirectory);
            AutoDetectDbKindFromConnection();
            EnsureSqliteFileFromConnection();
            EnsureMySqlFromConnection(); // fill MySQL fields from connection string if missing
        }

        public void Update(string eventName, object? payload = null)
        {
            // ostavljeno
        }

        public void BackupNow()
        {
            var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            if (_cfg.DbKind.Equals("sqlite", StringComparison.OrdinalIgnoreCase))
                BackupSqlite(stamp);
            else if (_cfg.DbKind.Equals("mysql", StringComparison.OrdinalIgnoreCase))
                BackupMySql(stamp);
            else
                throw new InvalidOperationException("Nepoznat DbKind (sqlite/mysql).");
        }

        public void StartDaily(int hours = 24)
        {
            SafeBackup();

            // <<< VAŽNO: eksplicitno System.Threading.Timer
            _timer = new System.Threading.Timer(_ => SafeBackup(),
                                                state: null,
                                                dueTime: TimeSpan.FromHours(hours),
                                                period:  TimeSpan.FromHours(hours));
        }

        public void StopDaily()
        {
            _timer?.Dispose();
            _timer = null;
        }

        private void SafeBackup()
        {
            try { BackupNow(); }
            catch (Exception ex) { Debug.WriteLine("[Backup ERROR] " + ex); }
        }

        private void BackupSqlite(string stamp)
        {
            if (string.IsNullOrWhiteSpace(_cfg.SqliteFilePath) || !File.Exists(_cfg.SqliteFilePath))
                throw new FileNotFoundException("SQLite .db fajl nije pronađen.", _cfg.SqliteFilePath);

            var dest = Path.Combine(_cfg.BackupDirectory, $"sqlite_{stamp}.db.bak");
            File.Copy(_cfg.SqliteFilePath, dest, overwrite: true);
        }

        private void BackupMySql(string stamp)
        {
            if (!File.Exists(_cfg.MySqlDumpPath))
                throw new FileNotFoundException("mysqldump.exe nije pronađen.", _cfg.MySqlDumpPath);

            if (string.IsNullOrWhiteSpace(_cfg.MySqlDatabase))
                throw new InvalidOperationException("MySqlDatabase nije podešen za bekap.");
            if (string.IsNullOrWhiteSpace(_cfg.MySqlUser))
                throw new InvalidOperationException("MySqlUser nije podešen za bekap.");
            if (string.IsNullOrWhiteSpace(_cfg.MySqlPassword))
                throw new InvalidOperationException(
                    "MySqlPassword nije podešen za bekap. Podesite lozinku u connection string-u (Password=...) " +
                    "ili u BackupConfig.MySqlPassword. U suprotnom mysqldump će prijaviti 'using password: NO'.");

            var dest = Path.Combine(_cfg.BackupDirectory, $"mysql_{_cfg.MySqlDatabase}_{stamp}.sql");

            var args = new StringBuilder()
                .Append($"--host={_cfg.MySqlHost} ")
                .Append($"--port={_cfg.MySqlPort} ")
                .Append($"--user=\"{_cfg.MySqlUser}\" ")
                .Append($"--password=\"{_cfg.MySqlPassword}\" ")
                .Append("--routines --events ")
                .Append($"--databases {_cfg.MySqlDatabase} ")
                .Append($"--result-file=\"{dest}\"");

            var psi = new ProcessStartInfo
            {
                FileName = _cfg.MySqlDumpPath,
                Arguments = args.ToString(),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            using var p = new Process { StartInfo = psi };
            p.Start();

            // Read output to avoid potential deadlocks
            var readOutTask = p.StandardOutput.ReadToEndAsync();
            var readErrTask = p.StandardError.ReadToEndAsync();

            // Timeout protection (120s)
            if (!p.WaitForExit(120_000))
            {
                try { p.Kill(entireProcessTree: true); } catch { /* ignore */ }
                throw new TimeoutException("mysqldump timeout (120s). Proverite kredencijale i mrežu.");
            }

            // Ensure output fully drained
            var stdOut = readOutTask.GetAwaiter().GetResult();
            var stdErr = readErrTask.GetAwaiter().GetResult();

            if (p.ExitCode != 0)
                throw new Exception($"mysqldump exit code {p.ExitCode}. {stdErr}");
        }

        private void AutoDetectDbKindFromConnection()
        {
            var cs = _connectionString.ToLowerInvariant();
            if (cs.Contains("server=") || cs.Contains("uid=") || cs.Contains("userid="))
                _cfg.DbKind = "mysql";
            else if (cs.Contains("data source=") || cs.Contains(".db"))
                _cfg.DbKind = "sqlite";
        }

        private void EnsureSqliteFileFromConnection()
        {
            if (_cfg.DbKind != "sqlite" || !string.IsNullOrWhiteSpace(_cfg.SqliteFilePath)) return;

            var m = Regex.Match(_connectionString, @"(?i)data\s*source\s*=\s*([^;]+)");
            if (m.Success) _cfg.SqliteFilePath = m.Groups[1].Value.Trim();
        }

        // NEW: fill missing MySQL fields from the connection string
        private void EnsureMySqlFromConnection()
        {
            if (!string.Equals(_cfg.DbKind, "mysql", StringComparison.OrdinalIgnoreCase))
                return;

            var kv = ParseConnectionString(_connectionString);

            if (string.IsNullOrWhiteSpace(_cfg.MySqlHost))
                _cfg.MySqlHost = FirstNonEmpty(kv, "Server", "Host", "Data Source") ?? "localhost";

            if (_cfg.MySqlPort <= 0)
            {
                var portStr = FirstNonEmpty(kv, "Port");
                if (int.TryParse(portStr, out var port) && port > 0) _cfg.MySqlPort = port;
                else _cfg.MySqlPort = 3306;
            }

            if (string.IsNullOrWhiteSpace(_cfg.MySqlUser))
                _cfg.MySqlUser = FirstNonEmpty(kv, "Uid", "User Id", "UserID", "User") ?? "root";

            if (string.IsNullOrWhiteSpace(_cfg.MySqlPassword))
                _cfg.MySqlPassword = FirstNonEmpty(kv, "Pwd", "Password") ?? "";

            if (string.IsNullOrWhiteSpace(_cfg.MySqlDatabase))
                _cfg.MySqlDatabase = FirstNonEmpty(kv, "Database", "Initial Catalog") ?? "";
        }

        private static Dictionary<string, string> ParseConnectionString(string cs)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var part in cs.Split(';'))
            {
                if (string.IsNullOrWhiteSpace(part)) continue;
                var kv = part.Split(new[] { '=' }, 2);
                if (kv.Length == 2) dict[kv[0].Trim()] = kv[1].Trim();
            }
            return dict;
        }

        private static string? FirstNonEmpty(Dictionary<string, string> dict, params string[] keys)
        {
            foreach (var k in keys)
                if (dict.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v))
                    return v;
            return null;
        }

        public void Dispose() => StopDaily();
    }
}
