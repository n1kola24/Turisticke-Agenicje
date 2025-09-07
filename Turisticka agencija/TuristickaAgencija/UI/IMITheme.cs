using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TuristickaAgencija.UI
{
    public static class ImiTheme
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#4A628A");
        public static readonly Color Accent = ColorTranslator.FromHtml("#FFC15E");
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceAlt = ColorTranslator.FromHtml("#F5F7FB");
        public static readonly Color Text = ColorTranslator.FromHtml("#1F2937");
        public static readonly Color SubtleText = ColorTranslator.FromHtml("#6B7280");

        public static Font GetBaseFont(float size = 10f, FontStyle style = FontStyle.Regular)
        {
            try { return new Font("Montserrat", size, style); }
            catch { return new Font("Segoe UI", size, style); }
        }

        public static void Apply(Form f)
        {
            f.BackColor = SurfaceAlt;
            f.Font = GetBaseFont(10f);
            StyleChildren(f.Controls);
        }

        private static void StyleChildren(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                switch (c)
                {
                    case Label lbl:
                        if (lbl.Font.FontFamily.Name != "Montserrat" && lbl.Font.FontFamily.Name != "Segoe UI")
                            lbl.Font = GetBaseFont(lbl.Font.Size, lbl.Font.Style);
                        break;

                    case Button btn:
                        StyleSecondary(btn);
                        break;

                    case GroupBox gb:
                        gb.BackColor = Surface;
                        gb.ForeColor = Text;
                        gb.Paint -= DrawGroupBoxBorder;
                        gb.Paint += DrawGroupBoxBorder;
                        break;

                    case RadioButton rb:
                        rb.ForeColor = Text;
                        rb.FlatStyle = FlatStyle.Standard;
                        break;
                }
                if (c.HasChildren) StyleChildren(c.Controls);
            }
        }

        public static void StylePrimary(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Padding(4, 2, 4, 2);
        }

        public static void StyleAccent(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Accent;
            btn.ForeColor = Color.Black;
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Padding(4, 2, 4, 2);
        }

        public static void StyleSecondary(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.Silver;
            btn.BackColor = Color.WhiteSmoke;
            btn.ForeColor = Text;
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Padding(4, 2, 4, 2);
        }

        // Border sa prorezom oko naslova (ne prelazi preko teksta)
        // Border sa prorezom oko naslova (DPI-aware, bez preklapanja teksta)
        private static void DrawGroupBoxBorder(object? sender, PaintEventArgs e)
        {
            if (sender is not GroupBox gb) return;

            // DPI skala (96 = 100%)
            float scale = gb.DeviceDpi / 96f;

            // Pravougaonik grupe
            Rectangle r = gb.ClientRectangle;

            // Izmeri tekst naslova (bez dodatnog "NoPadding" da ne potceni širinu)
            string text = gb.Text ?? string.Empty;
            Size textSize = TextRenderer.MeasureText(
                e.Graphics, text, gb.Font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPrefix
            );

            // Leva margina naslova i dodatni "fudge" da linija sigurno ne ide preko teksta
            int textLeft = (int)(8 * scale);                       // tipičan offset za GroupBox caption
            int extraPad = (int)(12 * scale);                      // bezbednosni razmak sa desne strane
            int textWidth = textSize.Width + extraPad;             // proširi "prorez" desno

            // Visina gornje linije – u nivou sa caption-om
            int topY = Math.Max((int)(12 * scale), textSize.Height / 2);

            using var pen = new Pen(Primary, 1.6f);

            // Levi, desni i donji okvir
            e.Graphics.DrawLine(pen, r.Left, topY, r.Left, r.Bottom - 1);
            e.Graphics.DrawLine(pen, r.Right - 1, topY, r.Right - 1, r.Bottom - 1);
            e.Graphics.DrawLine(pen, r.Left, r.Bottom - 1, r.Right - 1, r.Bottom - 1);

            // Gornja linija razbijena oko naslova
            int leftEnd = r.Left + textLeft - 2;
            int rightFrom = r.Left + textLeft + textWidth;

            // Clamp-uj da nikad ne pređemo bounds
            leftEnd = Math.Min(leftEnd, r.Right - 1);
            rightFrom = Math.Max(rightFrom, leftEnd + 1);

            if (leftEnd > r.Left)
                e.Graphics.DrawLine(pen, r.Left, topY, leftEnd, topY);

            if (rightFrom < r.Right - 1)
                e.Graphics.DrawLine(pen, rightFrom, topY, r.Right - 1, topY);
        }


        public static void StyleHeaderLabel(Label label)
        {
            label.Dock = DockStyle.Top;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.BackColor = Primary;
            label.ForeColor = Color.White;
            label.Font = GetBaseFont(16f, FontStyle.Bold);
            label.Padding = new Padding(16, 12, 16, 12);
            label.Height = 52;
        }

        public static void Highlight(Label label) => label.ForeColor = SubtleText;
        public static void Normal(Label label) => label.ForeColor = Text;
        
    /// <summary>
    /// Jednostavna procena da li je aktivna paleta tamna,
    /// na osnovu luminanse Surface boje.
    /// </summary>
    public static bool IsDark
    {
        get
        {
            // pretpostavljamo da već postoji ImiTheme.Surface (BackColor aplikacije)
            Color c = Surface;
            // sRGB luminansa
            double l = (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;
            return l < 0.5;
        }
    }

    /// <summary>
    /// Stilizuje kontrolu kao "input" u skladu sa temom (TextBox, ComboBox,
    /// DateTimePicker, NumericUpDown, ...). Možeš zvati i za običan Control.
    /// </summary>
    /// 
    /// // ⬇️ DODAJ OVO blizu ostalih “boja”
public static Color SurfaceSubtle
{
    get
    {
        // suptilno druga pozadina, bira se po temi
        return IsDark
            ? ColorTranslator.FromHtml("#14171A")  // tamni panel (footer/header podloga)
            : ColorTranslator.FromHtml("#EEF2F7"); // svetli panel
    }
}
// ⬇️ DODAJ OVO pored ostalih "Input" helpera
public static void InputDropDown(ComboBox cb)
{
    if (cb == null) return;

    // bazni input stil
    Input(cb);

    // dodatna poravnanja za ComboBox
    cb.FlatStyle = FlatStyle.Flat;
    cb.IntegralHeight = false;   // lepši dropdown bez presecanja
    cb.MaxDropDownItems = Math.Max(cb.MaxDropDownItems, 12);
    cb.DropDownWidth = Math.Max(cb.DropDownWidth, cb.Width + 32);
}

    public static void Input(Control c)
    {
        if (c == null) return;

        // osnovno
        c.ForeColor = Text;
        c.BackColor = Surface;
        c.Font = GetBaseFont(c.Font?.Size ?? 9f, c.Font?.Style ?? FontStyle.Regular);

        switch (c)
        {
            case TextBoxBase tb:
                tb.BorderStyle = BorderStyle.FixedSingle;
                break;

            case ComboBox cb:
                cb.FlatStyle = FlatStyle.Flat;
                // ne diramo DropDownStyle — ostaje kako si postavio u designeru
                cb.ForeColor = Text;
                cb.BackColor = Surface;
                break;

            case DateTimePicker dt:
                // samo koliko WinForms dozvoljava (popup kalendar)
                dt.ForeColor = Text;
                dt.BackColor = Surface;

                dt.CalendarForeColor = Text;
                dt.CalendarMonthBackground = Surface;
                dt.CalendarTitleBackColor = Primary;
                dt.CalendarTitleForeColor = Color.White;
                dt.CalendarTrailingForeColor = Color.FromArgb(
                    (int)(Text.R * 0.6), (int)(Text.G * 0.6), (int)(Text.B * 0.6));
                break;

            case NumericUpDown nud:
                nud.BorderStyle = BorderStyle.FixedSingle;
                nud.ForeColor = Text;
                nud.BackColor = Surface;
                break;
        }
    }

    /// <summary>
    /// Slučaj kada želiš više kontrola odjednom.
    /// </summary>
    public static void Input(params Control[] controls)
    {
        if (controls == null) return;
        foreach (var c in controls) Input(c);
    }
    }
}
