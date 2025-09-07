// Program.cs  (sa inicijalizacijom backup-a)
using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Patterns.ObserverBackup;
using System.IO;
using MySqlConnector;

namespace TuristickaAgencija;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using (var configSelector = new ConfigSelectorForm())
            {
                var dlg = configSelector.ShowDialog();
                if (dlg != DialogResult.OK)
                    return;

                ConfigurationManager.SetConfigPath(configSelector.SelectedConfigPath);
                var config = ConfigurationManager.Instance;

                if (config == null || string.IsNullOrWhiteSpace(config.ConnectionString))
                {
                    MessageBox.Show("Connection string nije podešen u konfiguraciji.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                IDatabaseConnection dbConnection = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);

                var ok = dbConnection.TestConnectionAsync().GetAwaiter().GetResult();
                if (!ok)
                {
                    MessageBox.Show("Ne mogu da uspostavim konekciju ka bazi podataka.", "Greška konekcije", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Build BackupConfig for MySQL (optional)
                BackupConfig? backupCfg = null;
                try
                {
                    var lower = config.ConnectionString.ToLowerInvariant();
                    var isMySql = lower.Contains("server=") || lower.Contains("host=") || lower.Contains("uid=") || lower.Contains("userid=");
                    if (isMySql)
                    {
                        var b = new MySqlConnectionStringBuilder(config.ConnectionString);
                        backupCfg = new BackupConfig
                        {
                            DbKind        = "mysql",
                            MySqlHost     = b.Server,
                            MySqlPort     = (int)b.Port,
                            MySqlUser     = b.UserID,
                            MySqlPassword = b.Password,
                            MySqlDatabase = b.Database,
                            // Podesite na stvarnu lokaciju mysqldump.exe ako želite MySQL bekap
                            MySqlDumpPath = @"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe"
                        };
                    }
                }
                catch
                {
                    // Ignoriši greške pri parsiranju backup konfiguracije
                }

                AppServices.InitializeBackup(dbConnection.ConnectionString, backupCfg);

                // Zakazivanje bekapa samo ako je pravilno podešen
                var needsDump = backupCfg != null && backupCfg.DbKind.Equals("mysql", StringComparison.OrdinalIgnoreCase);
                if (!needsDump || File.Exists(backupCfg!.MySqlDumpPath))
                {
                    AppServices.Backup.StartDaily(24);
                }

                ITravelAgencyFacade facade = new TravelAgencyFacade(dbConnection);
                var mainForm = new MainForm(facade);

                Task.Run(async () =>
                {
                    try
                    {
                        await DataAccess.DatabaseInitializer.InitializeDatabaseAsync();
                    }
                    catch (Exception ex)
                    {
                        mainForm.BeginInvoke(new Action(() =>
                            MessageBox.Show(mainForm,
                                $"Greška pri inicijalizaciji baze: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning)));
                    }
                });

                Application.Run(mainForm);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri pokretanju aplikacije: {ex.Message}", "Kritična greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
