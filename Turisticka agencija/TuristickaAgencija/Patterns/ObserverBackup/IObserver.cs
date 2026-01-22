namespace TuristickaAgencija.Patterns.ObserverBackup
{
    public interface IObserver
    {
        void Update(string eventName, object? payload = null);
    }
}
