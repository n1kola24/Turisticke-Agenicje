using System.Windows.Forms;

namespace TuristickaAgencija.Patterns.Decorator
{
    /// Abstraktna bazna klasa za Decorator pattern
    public abstract class FormDecoratorBase : IFormDecorator
    {
        protected IFormDecorator _decorator;

        /// Konstruktor za osnovni decorator
        public FormDecoratorBase()
        {
            _decorator = null;
        }

        /// Konstruktor za ulančavanje decorator-a
        /// <param name="decorator">Prethodni decorator u lancu</param>
        public FormDecoratorBase(IFormDecorator decorator)
        {
            _decorator = decorator;
        }

        /// Primeni dekoraciju - prvo pozovi prethodni decorator, zatim svoju dekoraciju
        public virtual void ApplyDecoration(Form form)
        {
            // Prvo primeni prethodni decorator (ako postoji)
            _decorator?.ApplyDecoration(form);
            
            // Zatim primeni svoju dekoraciju
            ApplySpecificDecoration(form);
        }

        /// Ukloni dekoraciju - prvo ukloni svoju, zatim prethodni decorator
        public virtual void RemoveDecoration(Form form)
        {
            // Prvo ukloni svoju dekoraciju
            RemoveSpecificDecoration(form);
            
            // Zatim ukloni prethodni decorator (ako postoji)
            _decorator?.RemoveDecoration(form);
        }

        /// Konkretna implementacija dekoracije - override u izvedenim klasama
        protected abstract void ApplySpecificDecoration(Form form);

        /// Konkretna implementacija uklanjanja dekoracije - override u izvedenim klasama
        protected abstract void RemoveSpecificDecoration(Form form);
    }
}
