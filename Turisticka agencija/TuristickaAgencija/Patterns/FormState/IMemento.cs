using System.Collections.Generic;

namespace TuristickaAgencija.Patterns.FormState
{
    public interface IMemento<T>
    {
        T GetState();
    }

    public interface IFormStateMemento : IMemento<Dictionary<string, object>>
    {
        DateTime Timestamp { get; }
        string Description { get; }
        IEnumerable<string> FieldNames { get; }
    }
}
