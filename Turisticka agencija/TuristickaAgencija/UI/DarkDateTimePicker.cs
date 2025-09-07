using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TuristickaAgencija.UI
{
    /// <summary>
    /// DateTimePicker koji forsira dark (i za edit deo + drop-down kalendar).
    /// Radi na Win10/11; na starijim Windowsima makar kalendar bude taman.
    /// </summary>
    public class DarkDateTimePicker : DateTimePicker
    {
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int pvAttribute, int cbAttribute);

        // Win10 1809 (19) / Win10 1903+ (20)
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_OLD = 19;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE     = 20;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            TryEnableDarkMode();
            ApplyDarkColors();
        }

        protected override void OnDropDown(EventArgs eventargs)
        {
            // svaki put kad otvoriš kalendar, osveži boje
            ApplyDarkColors();
            base.OnDropDown(eventargs);
        }

        private void TryEnableDarkMode()
        {
            try
            {
                int useDark = 1;
                // pokušaj novo
                DwmSetWindowAttribute(this.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int));
                // fallback na starije
                DwmSetWindowAttribute(this.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, ref useDark, sizeof(int));
                // i kaži common-controls da koristi dark varijantu
                SetWindowTheme(this.Handle, "DarkMode_Explorer", null);
            }
            catch { /* best-effort */ }
        }

        private void ApplyDarkColors()
        {
            bool dark = IsDark(SystemColors.ControlText, SystemColors.Window);
            if (!dark) dark = true; // forsiraj dark (možeš isključiti ako želiš auto)

            if (dark)
            {
                // edit deo (koliko WinForms dozvoli)
                this.BackColor = Color.FromArgb(52, 56, 63);
                this.ForeColor = Color.Gainsboro;

                // drop-down kalendar
                this.CalendarMonthBackground = Color.FromArgb(45, 48, 54);
                this.CalendarForeColor       = Color.Gainsboro;
                this.CalendarTitleBackColor  = Color.FromArgb(30, 33, 38);
                this.CalendarTitleForeColor  = Color.White;
                this.CalendarTrailingForeColor = Color.DimGray;
            }
        }

        private static bool IsDark(Color text, Color bg)
        {
            double L = (0.2126 * bg.R + 0.7152 * bg.G + 0.0722 * bg.B) / 255.0;
            return L < 0.5;
        }
    }
}
