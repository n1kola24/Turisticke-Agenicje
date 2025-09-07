using System.Windows.Forms;

namespace TuristickaAgencija.Patterns.Decorator
{
    /// Interface za Decorator pattern - omogućava dodavanje stilova formama
    public interface IFormDecorator
    {
        /// Primeni dekoraciju na formu
        void ApplyDecoration(Form form);
        
        /// Ukloni dekoraciju sa forme
        void RemoveDecoration(Form form);
    }
}
