namespace TuristickaAgencija.Patterns.Memento
{
    /// <summary>
    /// Interface za Memento pattern - predstavlja snimak stanja objekta
    /// </summary>
    /// <typeparam name="T">Tip objekta čije stanje memento čuva</typeparam>
    public interface IMemento<T>
    {
        /// <summary>
        /// Vraća objekat sa sačuvanim stanjem
        /// </summary>
        /// <returns>Objekat sa vraćenim stanjem</returns>
        T GetState();
    }
}