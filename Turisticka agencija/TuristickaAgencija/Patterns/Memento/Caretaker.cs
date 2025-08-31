namespace TuristickaAgencija.Patterns.Memento
{
    /// <summary>
    /// Caretaker - upravlja memento objektima i omogućava undo/redo funkcionalnost
    /// </summary>
    /// <typeparam name="TMemento">Tip memento objekta</typeparam>
    /// <typeparam name="TOriginal">Tip originalnog objekta</typeparam>
    public class Caretaker<TMemento, TOriginal> where TMemento : IMemento<TOriginal>
    {
        private readonly Stack<TMemento> _undoStack = new Stack<TMemento>();
        private readonly Stack<TMemento> _redoStack = new Stack<TMemento>();
        private readonly int _maxHistorySize;

        public Caretaker(int maxHistorySize = 50)
        {
            _maxHistorySize = maxHistorySize;
        }

        /// <summary>
        /// Da li postoji stanje za undo operaciju
        /// </summary>
        public bool CanUndo => _undoStack.Count > 0;

        /// <summary>
        /// Da li postoji stanje za redo operaciju
        /// </summary>
        public bool CanRedo => _redoStack.Count > 0;

        /// <summary>
        /// Broj dostupnih undo operacija
        /// </summary>
        public int UndoCount => _undoStack.Count;

        /// <summary>
        /// Broj dostupnih redo operacija
        /// </summary>
        public int RedoCount => _redoStack.Count;

        /// <summary>
        /// Čuva novo stanje u istoriji
        /// </summary>
        /// <param name="memento">Memento za čuvanje</param>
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

        /// <summary>
        /// Vraća prethodno stanje (undo operacija)
        /// </summary>
        /// <returns>Memento sa prethodnim stanjem ili null ako ne postoji</returns>
        public TMemento? Undo()
        {
            if (!CanUndo) return default(TMemento);
            
            var memento = _undoStack.Pop();
            _redoStack.Push(memento);
            return memento;
        }

        /// <summary>
        /// Vraća sledeće stanje (redo operacija)
        /// </summary>
        /// <returns>Memento sa sledećim stanjem ili null ako ne postoji</returns>
        public TMemento? Redo()
        {
            if (!CanRedo) return default(TMemento);
            
            var memento = _redoStack.Pop();
            _undoStack.Push(memento);
            return memento;
        }

        /// <summary>
        /// Briše svu istoriju
        /// </summary>
        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        /// <summary>
        /// Vraća listu svih dostupnih undo operacija
        /// </summary>
        /// <returns>Lista memento objekata za undo</returns>
        public IEnumerable<TMemento> GetUndoHistory()
        {
            return _undoStack.ToArray();
        }

        /// <summary>
        /// Vraća listu svih dostupnih redo operacija
        /// </summary>
        /// <returns>Lista memento objekata za redo</returns>
        public IEnumerable<TMemento> GetRedoHistory()
        {
            return _redoStack.ToArray();
        }
    }
}
