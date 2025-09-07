using System;
using System.IO;
using System.Windows.Forms;
using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.Patterns.ObserverBackup;
using TuristickaAgencija.Patterns.Decorator;

namespace TuristickaAgencija
{
    public partial class MainForm : Form, INotificationObserver<Notification>
    {
        private readonly ConfigurationManager _config;
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;

        public MainForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _config = ConfigurationManager.Instance;
            _notificationService = NotificationService.Instance;

            // Subscribe to notifications (tvoj postojeći Observer za notifikacije)
            _notificationService.Attach(this);

            InitializeForm();      // postojeća inicijalizacija forme
            InitializeBackupTab(); // NOVO: priprema i ožičenje Backup taba
        }

        private void InitializeForm()
        {
            // Naslov iz config-a
            this.Text = $"{_config.AgencyName} - Glavna forma";

            // Pozicija i stanje prozora
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // Handleri
            SetupEventHandlers();

            // Početno stanje UI (bez diranja baze)
            LoadInitialData();

            // Dodaj theme selection
            SetupThemeSelection();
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

                // Primeni trenutnu temu na formu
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

                // Primeni trenutnu temu na formu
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
            // Program.cs je već proverio konekciju i napravio _facade.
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
        //   BACKUP TAB (NOVO)
        // =========================
        private void InitializeBackupTab()
        {
            // Ako tab nije dodat u Designer-u, odustani (štiti od NullRef)
            if (tabPageBackup == null) return;

            // UI elementi
            var lbl = new Label
            {
                Left = 15,
                Top = 15,
                AutoSize = true,
                Text = "Direktorijum za bekap:"
            };

            var txtBackupDir = new TextBox
            {
                Left = 15,
                Top = 40,
                Width = 380,
                Text = new BackupConfig().BackupDirectory
            };

            var btnBrowse = new Button
            {
                Left = txtBackupDir.Right + 5,
                Top = 40,
                Width = 30,
                Height = 30,
                Text = "...",
                UseVisualStyleBackColor = true
            };

            var btnBackupNow = new Button
            {
                Left = 15,
                Top = 90,
                Width = 120,
                Height = 30,
                Text = "Backup now",
                Enabled = true,
                UseVisualStyleBackColor = true
            };

            var btnStartDaily = new Button
            {
                Left = btnBackupNow.Right + 10,
                Top = 90,
                Width = 110,
                Height = 30,
                Text = "Start 24h",
                Enabled = true,
                UseVisualStyleBackColor = true
            };

            var btnStopDaily = new Button
            {
                Left = btnStartDaily.Right + 10,
                Top = 90,
                Width = 90,
                Height = 30,
                Text = "Stop",
                Enabled = false, // startuje onemogućen, biće omogućen kad pokreneš 24h
                UseVisualStyleBackColor = true
            };

            // Browse folder
            btnBrowse.Click += (_, __) =>
            {
                using var fbd = new FolderBrowserDialog();
                if (fbd.ShowDialog() == DialogResult.OK)
                    txtBackupDir.Text = fbd.SelectedPath;
            };

            // Ručni backup
            btnBackupNow.Click += async (_, __) =>
            {
                try
                {
                    Directory.CreateDirectory(txtBackupDir.Text);

                    AppServices.InitializeBackup(
                        GetConnectionStringOrThrow(),
                        new BackupConfig { BackupDirectory = txtBackupDir.Text }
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

            // Start 24h raspored
            btnStartDaily.Click += (_, __) =>
            {
                try
                {
                    Directory.CreateDirectory(txtBackupDir.Text);

                    AppServices.InitializeBackup(
                        GetConnectionStringOrThrow(),
                        new BackupConfig { BackupDirectory = txtBackupDir.Text }
                    );

                    AppServices.Backup.StartDaily(24);
                    MessageBox.Show("Dnevni backup pokrenut.");
                    UpdateStatusBar("Dnevni backup pokrenut.");

                    // >>> Disable Start, Enable Stop
                    btnStartDaily.Enabled = false;
                    btnStopDaily.Enabled  = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Greška");
                    UpdateStatusBar("Greška pri pokretanju dnevnog backup-a.");
                }
            };

            // Stop raspored
            btnStopDaily.Click += (_, __) =>
            {
                AppServices.Backup.StopDaily();
                MessageBox.Show("Dnevni backup zaustavljen.");
                UpdateStatusBar("Dnevni backup zaustavljen.");

                // >>> Vrati dugmad u početno stanje
                btnStartDaily.Enabled = true;
                btnStopDaily.Enabled  = false;
            };

            // Dodaj kontrole na tab
            tabPageBackup.Controls.Clear();
            tabPageBackup.Controls.AddRange(new Control[]
            {
                lbl, txtBackupDir, btnBrowse, btnBackupNow, btnStartDaily, btnStopDaily
            });
        }

        /// Postavi theme selection koristeći Decorator pattern
        private void SetupThemeSelection()
        {
            // Kreiraj ToolStrip za theme selection u menu bar-u
            var themeToolStrip = new ToolStrip();
            
            // Dodaj label
            var lblTheme = new ToolStripLabel("Tema:");
            
            // Kreiraj ComboBox za izbor teme
            var cmbTheme = new ToolStripComboBox
            {
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Popuni dostupne teme
            var themes = ThemeManager.Instance.GetAvailableThemes();
            cmbTheme.Items.AddRange(themes.ToArray());
            cmbTheme.SelectedIndex = 0; // Default tema

            // Event handler za promenu teme
            cmbTheme.SelectedIndexChanged += (sender, e) =>
            {
                var selectedTheme = cmbTheme.SelectedItem?.ToString() ?? "Default";
                ThemeManager.Instance.ApplyTheme(this, selectedTheme);
                
                // Primeni temu i na sve otvorene forme
                foreach (Form openForm in Application.OpenForms)
                {
                    if (openForm != this)
                    {
                        ThemeManager.Instance.ApplyTheme(openForm, selectedTheme);
                    }
                }
            };

            // Dodaj kontrole u ToolStrip
            themeToolStrip.Items.Add(lblTheme);
            themeToolStrip.Items.Add(cmbTheme);
            
            // Postavi ToolStrip u gornji desni ugao
            themeToolStrip.Dock = DockStyle.None;
            themeToolStrip.Location = new System.Drawing.Point(this.Width - 200, 0);
            themeToolStrip.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Dodaj ToolStrip na formu
            this.Controls.Add(themeToolStrip);
            themeToolStrip.BringToFront();
        }
    }
}
