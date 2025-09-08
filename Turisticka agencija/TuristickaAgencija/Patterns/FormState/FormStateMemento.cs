using System.Collections.Generic;

namespace TuristickaAgencija.Patterns.FormState
{
    public class FormStateMemento : IFormStateMemento
    {
        private readonly Dictionary<string, object> _state;
        
        public DateTime Timestamp { get; }
        public string Description { get; }

        public FormStateMemento(Dictionary<string, object> state, string description = "")
        {
            _state = new Dictionary<string, object>(state);
            Timestamp = DateTime.Now;
            Description = string.IsNullOrWhiteSpace(description) ? $"Stanje forme - {Timestamp:HH:mm:ss}" : description;
        }

        public Dictionary<string, object> GetState()
        {
            return new Dictionary<string, object>(_state);
        }

        public object? GetFieldValue(string fieldName)
        {
            return _state.TryGetValue(fieldName, out var value) ? value : null;
        }

        public bool HasField(string fieldName)
        {
            return _state.ContainsKey(fieldName);
        }

        public int FieldCount => _state.Count;

        public IEnumerable<string> FieldNames => _state.Keys;

        public override string ToString()
        {
            return $"{Description} ({FieldCount} polja)";
        }
    }
}
