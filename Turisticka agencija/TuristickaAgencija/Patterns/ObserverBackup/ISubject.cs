using System.Collections.Generic;

namespace TuristickaAgencija.Patterns.ObserverBackup
{
    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify(string eventName, object? payload = null);
    }

    public class DatabaseSubject : ISubject
    {
        private readonly List<IObserver> _observers = new();
        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);
        public void Notify(string eventName, object? payload = null)
        {
            foreach (var o in _observers) o.Update(eventName, payload);
        }
    }
}
