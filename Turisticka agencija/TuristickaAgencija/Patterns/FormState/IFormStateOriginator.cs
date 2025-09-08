using System.Collections.Generic;

namespace TuristickaAgencija.Patterns.FormState
{
    public interface IFormStateOriginator
    {
        IFormStateMemento CreateMemento();
        void RestoreFromMemento(IFormStateMemento memento);
        Dictionary<string, object> GetCurrentState();
        void SetState(Dictionary<string, object> state);
    }
}
