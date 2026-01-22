using System.Windows.Forms;

namespace TuristickaAgencija.Patterns.Decorator
{
    /// Interface za Decorator pattern - omogućava dodavanje stilova formama
    public interface IFormDecorator
    {
        /// Primeni dekoraciju na formu
        /// <param name="form">Forma na koju se primenjuje dekoracija</param>
        void ApplyDecoration(Form form);
        
        /// Ukloni dekoraciju sa forme
        /// <param name="form">Forma sa koje se uklanja dekoracija</param>
        void RemoveDecoration(Form form);
    }
}
