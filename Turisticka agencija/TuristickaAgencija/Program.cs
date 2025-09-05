using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.DataAccess;

namespace TuristickaAgencija;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            // 1) Pokaži izbor config fajla na početku
            using (var configSelector = new ConfigSelectorForm())
            {
                if (configSelector.ShowDialog() != DialogResult.OK)
                    return;

                // 2) Postavi config path i učitaj ConnectionString
                ConfigurationManager.SetConfigPath(configSelector.SelectedConfigPath);
                var config = ConfigurationManager.Instance;

                if (config == null || string.IsNullOrWhiteSpace(config.ConnectionString))
                {
                    MessageBox.Show("Connection string nije podešen u konfiguraciji.",
                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3) Napravi DB konekciju i proveri je (bez diranja baze/sheme)
                var dbConnection = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
                var ok = dbConnection.TestConnectionAsync().GetAwaiter().GetResult();
                if (!ok)
                {
                    MessageBox.Show("Ne mogu da uspostavim konekciju ka bazi podataka.",
                        "Greška konekcije", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4) Napravi jedan Facade i prosledi ga glavnoj formi
                ITravelAgencyFacade facade = new TravelAgencyFacade(dbConnection);

                // IMPORTANT: MainForm treba da ima ctor: MainForm(ITravelAgencyFacade facade)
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
