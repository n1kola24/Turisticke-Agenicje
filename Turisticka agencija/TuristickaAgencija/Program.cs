// Program.cs  (sa inicijalizacijom backup-a)
using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Patterns.ObserverBackup;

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
                if (configSelector.ShowDialog() != DialogResult.OK)
                    return;

                ConfigurationManager.SetConfigPath(configSelector.SelectedConfigPath);
                var config = ConfigurationManager.Instance;

                if (config == null || string.IsNullOrWhiteSpace(config.ConnectionString))
                {
                    MessageBox.Show("Connection string nije podešen u konfiguraciji.",
                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var dbConnection = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
                var ok = dbConnection.TestConnectionAsync().GetAwaiter().GetResult();
                if (!ok)
                {
                    MessageBox.Show("Ne mogu da uspostavim konekciju ka bazi podataka.",
                        "Greška konekcije", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // >>> Observer + Backup init
                AppServices.InitializeBackup(dbConnection.ConnectionString);
                AppServices.Backup.StartDaily(24); // automatski bekap na 24h
                // <<<

                ITravelAgencyFacade facade = new TravelAgencyFacade(dbConnection);
                Application.Run(new MainForm(facade));
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri pokretanju aplikacije: {ex.Message}",
                "Kritična greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
