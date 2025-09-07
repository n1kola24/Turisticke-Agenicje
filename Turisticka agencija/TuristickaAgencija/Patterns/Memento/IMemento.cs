namespace TuristickaAgencija.Patterns.Memento
{
    public interface IMemento<T>
    {
        T GetState();
    }
}