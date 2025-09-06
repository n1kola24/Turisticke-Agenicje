using System;
using System.IO;

namespace TuristickaAgencija.Patterns.ObserverBackup
{
    public class BackupConfig
    {
        public string DbKind { get; set; } = "sqlite"; // auto-detekcija kasnije
        public string SqliteFilePath { get; set; } = "";

        // MySQL:
        public string MySqlHost { get; set; } = "localhost";
        public int    MySqlPort { get; set; } = 3306;
        public string MySqlUser { get; set; } = "root";
        public string MySqlPassword { get; set; } = "";
        public string MySqlDatabase { get; set; } = "turisticka_agencija";
        public string MySqlDumpPath { get; set; } =
            @"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe";

        public string BackupDirectory { get; set; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
    }
}
