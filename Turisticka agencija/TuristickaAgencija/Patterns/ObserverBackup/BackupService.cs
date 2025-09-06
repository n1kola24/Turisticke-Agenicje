using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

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
        }

        public void Update(string eventName, object? payload = null)
        {
            // Ako želiš inkrementalni backup po svakoj izmeni:
            // if (eventName == "DataChanged") SafeBackup();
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
            SafeBackup(); // odmah jedan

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

            var dest = Path.Combine(_cfg.BackupDirectory, $"mysql_{_cfg.MySqlDatabase}_{stamp}.sql");
            var args =
                $"--host={_cfg.MySqlHost} --port={_cfg.MySqlPort} -u{_cfg.MySqlUser} -p{_cfg.MySqlPassword} " +
                $"--routines --events --databases {_cfg.MySqlDatabase} --result-file=\"{dest}\"";

            var psi = new ProcessStartInfo
            {
                FileName = _cfg.MySqlDumpPath,
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var p = Process.Start(psi)!;
            p.WaitForExit();
            if (p.ExitCode != 0) throw new Exception($"mysqldump exit code {p.ExitCode}");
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

        public void Dispose() => StopDaily();
    }
}
