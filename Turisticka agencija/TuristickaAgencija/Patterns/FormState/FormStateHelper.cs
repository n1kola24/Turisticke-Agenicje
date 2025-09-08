using System.Collections.Generic;
using System.Windows.Forms;

namespace TuristickaAgencija.Patterns.FormState
{
    public static class FormStateHelper
    {
        public static Dictionary<string, object> ExtractFormState(Form form, Dictionary<string, string>? fieldMappings = null)
        {
            var state = new Dictionary<string, object>();
            ExtractControlState(form, state, fieldMappings);
            return state;
        }

        public static void RestoreFormState(Form form, Dictionary<string, object> state, Dictionary<string, string>? fieldMappings = null)
        {
            foreach (var kvp in state)
            {
                // fieldMappings mapira nazive kontrola na nazive polja
                // Treba da pronađemo kontrolu čiji je naziv polja kvp.Key
                string controlName = kvp.Key;
                
                // Ako imamo fieldMappings, pronađi kontrolu koja mapira na ovo polje
                if (fieldMappings != null)
                {
                    foreach (var mapping in fieldMappings)
                    {
                        if (mapping.Value == kvp.Key)
                        {
                            controlName = mapping.Key;
                            break;
                        }
                    }
                }
                
                var control = FindControlByName(form, controlName);
                
                if (control != null)
                {
                    SetControlValue(control, kvp.Value);
                }
            }
        }

        private static void ExtractControlState(Control parent, Dictionary<string, object> state, Dictionary<string, string>? fieldMappings)
        {
            foreach (Control control in parent.Controls)
            {
                if (!string.IsNullOrEmpty(control.Name))
                {
                    var fieldName = fieldMappings?.ContainsKey(control.Name) == true ? fieldMappings[control.Name] : control.Name;
                    var value = GetControlValue(control);
                    
                    if (value != null)
                    {
                        state[fieldName] = value;
                    }
                }

                // Rekurzivno za child kontrole
                if (control.HasChildren)
                {
                    ExtractControlState(control, state, fieldMappings);
                }
            }
        }

        private static object? GetControlValue(Control control)
        {
            return control switch
            {
                TextBox textBox => textBox.Text,
                ComboBox comboBox => comboBox.SelectedItem?.ToString() ?? comboBox.Text,
                CheckBox checkBox => checkBox.Checked,
                RadioButton radioButton => radioButton.Checked,
                DateTimePicker dateTimePicker => dateTimePicker.Value,
                NumericUpDown numericUpDown => numericUpDown.Value,
                CheckedListBox checkedListBox => GetCheckedListBoxValues(checkedListBox),
                ListBox listBox => listBox.SelectedItem?.ToString(),
                _ => null
            };
        }

        private static void SetControlValue(Control control, object value)
        {
            try
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Text = value?.ToString() ?? "";
                        break;
                    case ComboBox comboBox:
                        if (value != null)
                        {
                            var stringValue = value.ToString();
                            var index = comboBox.Items.IndexOf(stringValue);
                            if (index >= 0)
                                comboBox.SelectedIndex = index;
                            else
                                comboBox.Text = stringValue;
                        }
                        break;
                    case CheckBox checkBox:
                        if (value is bool boolValue)
                            checkBox.Checked = boolValue;
                        break;
                    case RadioButton radioButton:
                        if (value is bool radioValue)
                            radioButton.Checked = radioValue;
                        break;
                    case DateTimePicker dateTimePicker:
                        if (value is DateTime dateValue)
                            dateTimePicker.Value = dateValue;
                        break;
                    case NumericUpDown numericUpDown:
                        if (decimal.TryParse(value?.ToString(), out var decimalValue))
                            numericUpDown.Value = Math.Max(numericUpDown.Minimum, Math.Min(numericUpDown.Maximum, decimalValue));
                        break;
                    case ListBox listBox:
                        if (value != null)
                        {
                            var stringValue = value.ToString();
                            var index = listBox.Items.IndexOf(stringValue);
                            if (index >= 0)
                                listBox.SelectedIndex = index;
                        }
                        break;
                }
            }
            catch
            {
                // Ignoriši greške pri postavljanju vrednosti
            }
        }

        private static List<string> GetCheckedListBoxValues(CheckedListBox checkedListBox)
        {
            var values = new List<string>();
            for (int i = 0; i < checkedListBox.CheckedItems.Count; i++)
            {
                values.Add(checkedListBox.CheckedItems[i]?.ToString() ?? "");
            }
            return values;
        }

        private static Control? FindControlByName(Control parent, string name)
        {
            if (parent.Name == name)
                return parent;

            foreach (Control control in parent.Controls)
            {
                var found = FindControlByName(control, name);
                if (found != null)
                    return found;
            }

            return null;
        }
    }
}
