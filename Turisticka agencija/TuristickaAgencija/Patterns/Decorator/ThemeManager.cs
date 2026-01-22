using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TuristickaAgencija.Patterns.Decorator
{
    /// Manager za upravljanje temama koristeći Decorator pattern
    /// Singleton pattern za globalni pristup
    public class ThemeManager
    {
        private static ThemeManager _instance;
        private static readonly object _lock = new object();

        private IFormDecorator _currentTheme;
        private readonly Dictionary<string, IFormDecorator> _availableThemes;

        private ThemeManager()
        {
            _availableThemes = new Dictionary<string, IFormDecorator>
            {
                { "Default", null },  // Svetla tema (bez decorator-a)
                { "Dark", new DarkThemeDecorator() }
            };

            _currentTheme = null; // Default tema
        }

        public static ThemeManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ThemeManager();
                        }
                    }
                }
                return _instance;
            }
        }

        /// Primeni temu na formu
        /// <param name="form">Forma na koju se primenjuje tema</param>
        /// <param name="themeName">Naziv teme</param>
        public void ApplyTheme(Form form, string themeName)
        {
            if (form == null) return;

            // Ukloni trenutnu temu
            if (_currentTheme != null)
            {
                _currentTheme.RemoveDecoration(form);
            }

            // Postavi novu temu
            if (_availableThemes.TryGetValue(themeName, out var newTheme))
            {
                _currentTheme = newTheme;
                
                // Ako je nova tema null (Default), eksplicitno vrati na default stil
                if (_currentTheme == null)
                {
                    RestoreDefaultTheme(form);
                }
                else
                {
                    _currentTheme.ApplyDecoration(form);
                }
            }
        }

        /// Primeni trenutnu temu na formu
        /// <param name="form">Forma na koju se primenjuje tema</param>
        public void ApplyCurrentTheme(Form form)
        {
            if (_currentTheme == null)
            {
                // Ako je trenutna tema Default (null), eksplicitno vrati na default stil
                RestoreDefaultTheme(form);
            }
            else
            {
                _currentTheme.ApplyDecoration(form);
            }
        }

        /// Ukloni trenutnu temu sa forme
        /// <param name="form">Forma sa koje se uklanja tema</param>
        public void RemoveCurrentTheme(Form form)
        {
            _currentTheme?.RemoveDecoration(form);
        }

        /// Vrati listu dostupnih tema
        /// <returns>Lista naziva tema</returns>
        public List<string> GetAvailableThemes()
        {
            return new List<string>(_availableThemes.Keys);
        }

        /// Vrati naziv trenutne teme
        /// <returns>Naziv trenutne teme</returns>
        public string GetCurrentThemeName()
        {
            foreach (var theme in _availableThemes)
            {
                if (theme.Value == _currentTheme)
                {
                    return theme.Key;
                }
            }
            return "Default";
        }

        /// Vrati formu na default stil (bez decorator-a)
        /// <param name="form">Forma koja se vraća na default stil</param>
        private void RestoreDefaultTheme(Form form)
        {
            // Vrati formu na default boje
            form.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            form.ForeColor = System.Drawing.SystemColors.ControlText;

            // Vrati sve kontrole na default stil
            RestoreDefaultControls(form.Controls);
        }

        /// Vrati kontrole na default stil
        /// <param name="controls">Kolekcija kontrola</param>
        private void RestoreDefaultControls(System.Windows.Forms.Control.ControlCollection controls)
        {
            foreach (System.Windows.Forms.Control control in controls)
            {
                if (control is System.Windows.Forms.Button button)
                {
                    button.BackColor = System.Drawing.SystemColors.Control;
                    button.ForeColor = System.Drawing.SystemColors.ControlText;
                    button.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
                    button.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
                }
                else if (control is System.Windows.Forms.TextBox textBox)
                {
                    textBox.BackColor = System.Drawing.SystemColors.Window;
                    textBox.ForeColor = System.Drawing.SystemColors.WindowText;
                    textBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
                }
                else if (control is System.Windows.Forms.ComboBox comboBox)
                {
                    comboBox.BackColor = System.Drawing.SystemColors.Window;
                    comboBox.ForeColor = System.Drawing.SystemColors.WindowText;
                    comboBox.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
                }
                else if (control is System.Windows.Forms.DataGridView dataGrid)
                {
                    dataGrid.BackgroundColor = System.Drawing.SystemColors.Window;
                    dataGrid.ForeColor = System.Drawing.SystemColors.WindowText;
                    dataGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.SystemColors.Control;
                    dataGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
                    dataGrid.DefaultCellStyle.BackColor = System.Drawing.SystemColors.Window;
                    dataGrid.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
                    dataGrid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.SystemColors.ControlLight;
                }
                else if (control is System.Windows.Forms.Label label)
                {
                    label.ForeColor = System.Drawing.SystemColors.ControlText;
                }

                // Rekurzivno vrati child kontrole na default stil
                if (control.HasChildren)
                {
                    RestoreDefaultControls(control.Controls);
                }
            }
        }
    }
}
