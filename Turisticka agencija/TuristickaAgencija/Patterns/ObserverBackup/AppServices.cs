namespace TuristickaAgencija.Patterns.ObserverBackup
{
    public static class AppServices
    {
        public static readonly DatabaseSubject DbSubject = new();
        public static BackupService Backup { get; private set; } = null!;

        public static void InitializeBackup(string connectionString, BackupConfig? cfg = null)
        {
            cfg ??= new BackupConfig();
            Backup = new BackupService(cfg, connectionString);
            // Ako želiš da Backup sluša DataChanged notifikacije:
            DbSubject.Attach(Backup);
        }
    }
}
