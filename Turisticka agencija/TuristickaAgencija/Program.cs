using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;

namespace TuristickaAgencija;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        try
        {
            // Pokaži config selector na početku
            using (var configSelector = new ConfigSelectorForm())
            {
                if (configSelector.ShowDialog() == DialogResult.OK)
                {
                    // Postavi config path u ConfigurationManager
                    ConfigurationManager.SetConfigPath(configSelector.SelectedConfigPath);
                    
                    // Pokreni glavnu aplikaciju
                    Application.Run(new MainForm());
                }
                else
                {
                    // Korisnik je otkazao izbor config-a
                    MessageBox.Show("Aplikacija se zatvarva jer nije izabrana konfiguracija.", 
                                  "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri pokretanju aplikacije: {ex.Message}", 
                          "Kritična greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }    
}