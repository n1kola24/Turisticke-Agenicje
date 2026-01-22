using System.Drawing;
using System.Windows.Forms;

namespace TuristickaAgencija.Patterns.Decorator
{
    /// Konkretni Decorator za tamnu temu
    public class DarkThemeDecorator : FormDecoratorBase
    {
        public DarkThemeDecorator() : base() { }
        public DarkThemeDecorator(IFormDecorator decorator) : base(decorator) { }

        protected override void ApplySpecificDecoration(Form form)
        {
            // Moderna tamna tema - tamne boje umesto crnih
            form.BackColor = Color.FromArgb(40, 44, 52);  // Tamno plava-siva (VS Code style)
            form.ForeColor = Color.FromArgb(220, 220, 220);

            // Stilizuj sve kontrole na formi
            ApplyDarkThemeToControls(form.Controls);
        }

        protected override void RemoveSpecificDecoration(Form form)
        {
            // Vrati na moderne default boje
            form.BackColor = Color.FromArgb(248, 249, 250);
            form.ForeColor = SystemColors.ControlText;

            // Vrati kontrole na default stil
            RemoveDarkThemeFromControls(form.Controls);
        }

        private void ApplyDarkThemeToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Button button)
                {
                    // Zadrži originalne boje dugmića ako su već postavljene
                    if (button.BackColor == Color.FromArgb(46, 204, 113) || // Zelena
                        button.BackColor == Color.FromArgb(52, 152, 219) || // Plava  
                        button.BackColor == Color.FromArgb(231, 76, 60))    // Crvena
                    {
                        // Zadrži originalne boje - samo malo tamnije
                        var originalColor = button.BackColor;
                        button.BackColor = Color.FromArgb(
                            Math.Max(0, originalColor.R - 20),
                            Math.Max(0, originalColor.G - 20), 
                            Math.Max(0, originalColor.B - 20));
                    }
                    else
                    {
                        button.BackColor = Color.FromArgb(60, 64, 72); // Tamno plava-siva
                    }
                    button.ForeColor = Color.White;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = Color.FromArgb(80, 84, 92);
                }
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = Color.FromArgb(60, 64, 72); // Tamno plava-siva
                    textBox.ForeColor = Color.White;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.BackColor = Color.FromArgb(60, 60, 63);
                    comboBox.ForeColor = Color.White;
                    comboBox.FlatStyle = FlatStyle.Flat;
                }
                else if (control is DataGridView dataGrid)
                {
                    dataGrid.BackgroundColor = Color.FromArgb(40, 44, 52); // Tamno plava-siva
                    dataGrid.ForeColor = Color.White;
                    dataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 64, 72);
                    dataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dataGrid.DefaultCellStyle.BackColor = Color.FromArgb(40, 44, 52);
                    dataGrid.DefaultCellStyle.ForeColor = Color.White;
                    dataGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(50, 54, 62);
                }
                else if (control is Label label)
                {
                    label.ForeColor = Color.White;
                }

                // Rekurzivno stilizuj child kontrole
                if (control.HasChildren)
                {
                    ApplyDarkThemeToControls(control.Controls);
                }
            }
        }

        private void RemoveDarkThemeFromControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Button button)
                {
                    button.BackColor = SystemColors.Control;
                    button.ForeColor = SystemColors.ControlText;
                    button.FlatStyle = FlatStyle.Standard;
                }
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = SystemColors.Window;
                    textBox.ForeColor = SystemColors.WindowText;
                    textBox.BorderStyle = BorderStyle.Fixed3D;
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.BackColor = SystemColors.Window;
                    comboBox.ForeColor = SystemColors.WindowText;
                    comboBox.FlatStyle = FlatStyle.Standard;
                }
                else if (control is DataGridView dataGrid)
                {
                    dataGrid.BackgroundColor = SystemColors.Window;
                    dataGrid.ForeColor = SystemColors.WindowText;
                    dataGrid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
                    dataGrid.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
                    dataGrid.DefaultCellStyle.BackColor = SystemColors.Window;
                    dataGrid.DefaultCellStyle.ForeColor = SystemColors.WindowText;
                }
                else if (control is Label label)
                {
                    label.ForeColor = SystemColors.ControlText;
                }

                // Rekurzivno ukloni stil sa child kontrola
                if (control.HasChildren)
                {
                    RemoveDarkThemeFromControls(control.Controls);
                }
            }
        }
    }
}
