namespace TuristickaAgencija.Patterns.Memento
{
    public class Caretaker<TMemento, TOriginal> where TMemento : IMemento<TOriginal>
    {
        private readonly Stack<TMemento> _undoStack = new Stack<TMemento>();
        private readonly Stack<TMemento> _redoStack = new Stack<TMemento>();
        private readonly int _maxHistorySize;

        public Caretaker(int maxHistorySize = 50)
        {
            _maxHistorySize = maxHistorySize;
        }

        public bool CanUndo => _undoStack.Count > 0;

        public bool CanRedo => _redoStack.Count > 0;

        public int UndoCount => _undoStack.Count;

        public int RedoCount => _redoStack.Count;

        public void Save(TMemento memento)
        {
            _undoStack.Push(memento);
            
            // Ograniči veličinu istorije
            if (_undoStack.Count > _maxHistorySize)
            {
                var tempStack = new Stack<TMemento>();
                for (int i = 0; i < _maxHistorySize - 1; i++)
                {
                    tempStack.Push(_undoStack.Pop());
                }
                _undoStack.Clear();
                while (tempStack.Count > 0)
                {
                    _undoStack.Push(tempStack.Pop());
                }
            }
            
            // Obriši redo istoriju kada se sačuva novo stanje
            _redoStack.Clear();
        }

        public TMemento? Undo()
        {
            if (!CanUndo) return default(TMemento);
            
            var memento = _undoStack.Pop();
            _redoStack.Push(memento);
            return memento;
        }

        public TMemento? Redo()
        {
            if (!CanRedo) return default(TMemento);
            
            var memento = _redoStack.Pop();
            _undoStack.Push(memento);
            return memento;
        }

        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        public IEnumerable<TMemento> GetUndoHistory()
        {
            return _undoStack.ToArray();
        }

        public IEnumerable<TMemento> GetRedoHistory()
        {
            return _redoStack.ToArray();
        }
    }
}
