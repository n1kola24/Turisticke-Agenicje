using System;
using System.Windows.Forms;
using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;   // IConfigFacade, ConfigFacade, ITravelAgencyFacade, TravelAgencyFacade
using TuristickaAgencija.DataAccess;        // DatabaseConnectionFactory + repo-i

namespace TuristickaAgencija
{
    internal static class Program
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
                // 1) Startup / config sloj
                var configFacade = new ConfigFacade();

                using (var configSelector = new ConfigSelectorForm(configFacade))
                {
                    if (configSelector.ShowDialog() != DialogResult.OK || !configSelector.ConfigSelected)
                        return;

                    // (opciono) možeš prikazati preview korisniku:
                    var preview = configFacade.ReadPreview(configSelector.SelectedConfigPath);
                    // ali nemoj direktno postavljati ConnectionString/AgencyName — koristi SetConfigPath:
                    ConfigurationManager.SetConfigPath(configSelector.SelectedConfigPath);

                    // sanity check da je konfiguracija učitana
                    var cm = ConfigurationManager.Instance;
                    if (string.IsNullOrWhiteSpace(cm.ConnectionString))
                    {
                        MessageBox.Show("Konfiguracija nije učitana (prazan ConnectionString).", "Greška",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // 2) Domain sloj: konekcija, repo-i i app facade
                var conn = DatabaseConnectionFactory.CreateConnection(ConfigurationManager.Instance.ConnectionString);

                var destRepo   = new DestinationRepository(conn);
                var packRepo   = new PackageRepository(conn);
                var clientRepo = new ClientRepository(conn);
                var resRepo    = new ReservationRepository(conn);

                var appFacade = new TravelAgencyFacade(destRepo, packRepo, clientRepo, resRepo);

                // 3) Glavna forma prima facade (MainForm treba da ima konstruktor MainForm(ITravelAgencyFacade facade))
                Application.Run(new MainForm(appFacade));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri pokretanju aplikacije: {ex.Message}",
                    "Kritična greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
