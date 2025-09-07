using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.Patterns.ObserverBackup;
using TuristickaAgencija.Patterns.Decorator;
using TuristickaAgencija.UI; // IMIEvent tema

namespace TuristickaAgencija
{
    public partial class MainForm : Form, INotificationObserver<Notification>
    {
        private readonly ConfigurationManager _config;
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;

        // Backup tab – kontrole za fino poravnanje
        private GroupBox _gbBackup;
        private Label _lblBackupDir;
        private TextBox _txtBackupDir;
        private Button _btnBrowse;
        private Button _btnBackupNow;
        private Button _btnStartDaily;
        private Button _btnStopDaily;

        public MainForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _config = ConfigurationManager.Instance;
            _notificationService = NotificationService.Instance;

            // Observer (postojeći)
            _notificationService.Attach(this);

            InitializeForm();      // postojeća inicijalizacija forme
            InitializeBackupTab(); // IMIEvent-stilizovan Backup tab
        }

        private void InitializeForm()
        {
            // Naslov iz config-a
            this.Text = $"{_config.AgencyName} - Glavna forma";

            // Pozicija i stanje prozora
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // Primeni IMIEvent temu na formu i ljusku
            ApplyShellTheme();

            // Handleri
            SetupEventHandlers();

            // Početno stanje UI (bez diranja baze)
            LoadInitialData();

            // Theme picker (Decorator/ThemeManager) – u header panelu, desno
            SetupThemeSelection();
        }

        private void ApplyShellTheme()
        {
            // Globalna tema za formu
            ImiTheme.Apply(this);

            // Header panel & naslov
            panelHeader.BackColor = ImiTheme.Primary;
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = ImiTheme.GetBaseFont(16f, FontStyle.Bold);

            // Config button styling
            btnConfig.BackColor = Color.FromArgb(128, 128, 128);
            btnConfig.ForeColor = Color.White;
            btnConfig.FlatStyle = FlatStyle.Flat;
            btnConfig.FlatAppearance.BorderSize = 0;
            btnConfig.Font = ImiTheme.GetBaseFont(10f, FontStyle.Bold);

            // Status bar
            statusStrip1.BackColor = ImiTheme.Primary;
            statusStrip1.ForeColor = Color.White;
            toolStripStatusLabel1.ForeColor = Color.White;

            // TabControl font
            tabControl1.Font = ImiTheme.GetBaseFont(10f, FontStyle.Regular);
            foreach (TabPage tp in tabControl1.TabPages)
            {
                tp.BackColor = ImiTheme.Surface;
                tp.ForeColor = ImiTheme.Text;
            }
        }

        private void SetupEventHandlers()
        {
            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;

            // Učitaj klijente na startu
            LoadClientFormInTab();
        }

        private void TabControl1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            switch (tabControl1.SelectedIndex)
            {
                case 0: // Klijenti
                    LoadClientFormInTab();
                    break;
                case 1: // Paketi
                    LoadPackageFormInTab();
                    break;
                case 2: // Rezervacije
                    LoadReservationFormInTab();
                    break;
                case 3: // Backup
                    UpdateStatusBar("Backup panel spreman.");
                    break;
            }
        }

        private string GetConnectionStringOrThrow()
        {
            var cs = _config?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException("ConnectionString nije podešen u konfiguraciji.");
            return cs!;
        }

        private void LoadClientFormInTab()
        {
            try
            {
                tabPageClients.Controls.Clear();

                var clientForm = new ClientForm(_facade)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };

                // Primeni trenutnu temu na formu
                ThemeManager.Instance.ApplyCurrentTheme(clientForm);

                tabPageClients.Controls.Add(clientForm);
                clientForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju forme za klijente: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPackageFormInTab()
        {
            try
            {
                tabPagePackages.Controls.Clear();

                var packageForm = new PackageForm(_facade)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };

                ThemeManager.Instance.ApplyCurrentTheme(packageForm);

                tabPagePackages.Controls.Add(packageForm);
                packageForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju forme za pakete: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReservationFormInTab()
        {
            try
            {
                tabPageReservations.Controls.Clear();

                var reservationForm = new ReservationForm(_facade)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };

                ThemeManager.Instance.ApplyCurrentTheme(reservationForm);

                tabPageReservations.Controls.Add(reservationForm);
                reservationForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju forme za rezervacije: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadInitialData()
        {
            UpdateStatusBar("Aplikacija je spremna.");
        }

        private void UpdateStatusBar(string message)
        {
            if (toolStripStatusLabel1 != null)
                toolStripStatusLabel1.Text = message;

            Console.WriteLine($"Status: {message}");
        }

        public void Update(Notification notification)
        {
            // Observer za sistem notifikacija (postojeći)
            BeginInvoke(new Action(() =>
            {
                UpdateStatusBar($"{notification.Type}: {notification.Message}");
            }));
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }

        // =========================
        //   BACKUP TAB (IMIEvent)
        // =========================
        private void InitializeBackupTab()
        {
            if (tabPageBackup == null) return;

            tabPageBackup.Controls.Clear();

            // GroupBox kao okvir (sa našim borderom)
            _gbBackup = new GroupBox
            {
                Text = "Podešavanja bekapa",
                Left = 16,
                Top = 16,
                Width = Math.Max(600, tabPageBackup.ClientSize.Width - 32),
                Height = 170,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            tabPageBackup.Controls.Add(_gbBackup);

            // Labela
            _lblBackupDir = new Label
            {
                AutoSize = true,
                Text = "Direktorijum za bekap:",
                Left = 12,
                Top = 32
            };

            // TextBox (širina po parentu)
            _txtBackupDir = new TextBox
            {
                Left = 12,
                Top = _lblBackupDir.Bottom + 6,
                Width = _gbBackup.Width - 12 - 12 - 36, // ostavi mesta za "..."
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Text = new BackupConfig().BackupDirectory
            };

            // Browse dugme
            _btnBrowse = new Button
            {
                Text = "...",
                Width = 30,
                Height = _txtBackupDir.Height,
                Top = _txtBackupDir.Top,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Left = _gbBackup.Width - 12 - 30
            };

            // Red dugmadi
            _btnBackupNow = new Button
            {
                Text = "Backup now",
                Width = 120,
                Height = 32,
                Left = 12,
                Top = _txtBackupDir.Bottom + 12
            };

            _btnStartDaily = new Button
            {
                Text = "Start 24h",
                Width = 110,
                Height = 32,
                Left = _btnBackupNow.Right + 10,
                Top = _btnBackupNow.Top
            };

            _btnStopDaily = new Button
            {
                Text = "Stop",
                Width = 90,
                Height = 32,
                Left = _btnStartDaily.Right + 10,
                Top = _btnBackupNow.Top,
                Enabled = false
            };

            // Stilovi (IMIEvent)
            ImiTheme.Highlight(_lblBackupDir);
            ImiTheme.StyleSecondary(_btnBrowse);
            ImiTheme.StylePrimary(_btnBackupNow);
            ImiTheme.StyleAccent(_btnStartDaily);
            ImiTheme.StyleSecondary(_btnStopDaily);

            // Dodaj u groupbox
            _gbBackup.Controls.AddRange(new Control[]
            {
                _lblBackupDir, _txtBackupDir, _btnBrowse, _btnBackupNow, _btnStartDaily, _btnStopDaily
            });

            // Eventi
            _btnBrowse.Click += (_, __) =>
            {
                using var fbd = new FolderBrowserDialog();
                if (fbd.ShowDialog() == DialogResult.OK)
                    _txtBackupDir.Text = fbd.SelectedPath;
            };

            _btnBackupNow.Click += async (_, __) =>
            {
                try
                {
                    Directory.CreateDirectory(_txtBackupDir.Text);

                    AppServices.InitializeBackup(
                        GetConnectionStringOrThrow(),
                        new BackupConfig { BackupDirectory = _txtBackupDir.Text }
                    );

                    // Run on background to avoid UI freeze
                    await Task.Run(() => AppServices.Backup.BackupNow());

                    MessageBox.Show("Backup završen.");
                    UpdateStatusBar("Backup završen.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška");
                    UpdateStatusBar("Greška pri backup-u.");
                }
            };

            _btnStartDaily.Click += (_, __) =>
            {
                try
                {
                    Directory.CreateDirectory(_txtBackupDir.Text);

                    AppServices.InitializeBackup(
                        GetConnectionStringOrThrow(),
                        new BackupConfig { BackupDirectory = _txtBackupDir.Text }
                    );

                    AppServices.Backup.StartDaily(24);
                    MessageBox.Show("Dnevni backup pokrenut.");
                    UpdateStatusBar("Dnevni backup pokrenut.");

                    _btnStartDaily.Enabled = false;
                    _btnStopDaily.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška");
                    UpdateStatusBar("Greška pri pokretanju dnevnog backup-a.");
                }
            };

            _btnStopDaily.Click += (_, __) =>
            {
                AppServices.Backup.StopDaily();
                MessageBox.Show("Dnevni backup zaustavljen.");
                UpdateStatusBar("Dnevni backup zaustavljen.");

                _btnStartDaily.Enabled = true;
                _btnStopDaily.Enabled = false;
            };

            // Reaguj na promenu veličine parenta (da Browse ostane u ravni)
            _gbBackup.Resize += (_, __) =>
            {
                _txtBackupDir.Width = _gbBackup.Width - 12 - 12 - 36;
                _btnBrowse.Left = _gbBackup.Width - 12 - 30;
            };
        }

        /// Theme picker u header panelu (Decorator/ThemeManager)
        private void SetupThemeSelection()
        {
            var themeToolStrip = new ToolStrip
            {
                Dock = DockStyle.None,
                GripStyle = ToolStripGripStyle.Hidden,
                Renderer = new ToolStripProfessionalRenderer(),
                RightToLeft = RightToLeft.No,
                Font = ImiTheme.GetBaseFont(9.5f)
            };

            var lblTheme = new ToolStripLabel("Tema:");
            var cmbTheme = new ToolStripComboBox
            {
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var themes = ThemeManager.Instance.GetAvailableThemes();
            cmbTheme.Items.AddRange(themes.ToArray());
            if (cmbTheme.Items.Count > 0) cmbTheme.SelectedIndex = 0;

            cmbTheme.SelectedIndexChanged += (sender, e) =>
            {
                var selectedTheme = cmbTheme.SelectedItem?.ToString() ?? "Default";
                ThemeManager.Instance.ApplyTheme(this, selectedTheme);
                foreach (Form openForm in Application.OpenForms)
                {
                    if (openForm != this)
                        ThemeManager.Instance.ApplyTheme(openForm, selectedTheme);
                }
            };

            themeToolStrip.Items.Add(lblTheme);
            themeToolStrip.Items.Add(cmbTheme);

            // Stavi u header (desno)
            panelHeader.Controls.Add(themeToolStrip);
            themeToolStrip.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            themeToolStrip.Location = new Point(panelHeader.Width - themeToolStrip.PreferredSize.Width - 12, 16);
            panelHeader.Resize += (_, __) =>
            {
                themeToolStrip.Location = new Point(panelHeader.Width - themeToolStrip.PreferredSize.Width - 12, 16);
            };
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show(
                    "Da li želite da restartujete aplikaciju?\n\n" +
                    "Ovo će omogućiti da promenite konfiguraciju baze podataka (SQLite/MySQL) pri sledećem pokretanju.",
                    "Restart aplikacije",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Restart();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri restartovanju aplikacije: {ex.Message}", 
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
