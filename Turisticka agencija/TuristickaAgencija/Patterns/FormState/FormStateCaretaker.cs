using System.Collections.Generic;

namespace TuristickaAgencija.Patterns.FormState
{
    public class FormStateCaretaker
    {
        private readonly Stack<IFormStateMemento> _undoStack;
        private readonly Stack<IFormStateMemento> _redoStack;
        private readonly int _maxHistorySize;

        public FormStateCaretaker(int maxHistorySize = 20)
        {
            _undoStack = new Stack<IFormStateMemento>();
            _redoStack = new Stack<IFormStateMemento>();
            _maxHistorySize = maxHistorySize;
        }

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public int UndoCount => _undoStack.Count;
        public int RedoCount => _redoStack.Count;

        public void SaveState(IFormStateMemento memento)
        {
            if (memento == null) return;

            _undoStack.Push(memento);

            // Ograniči veličinu istorije
            if (_undoStack.Count > _maxHistorySize)
            {
                var tempStack = new Stack<IFormStateMemento>();
                for (int i = 0; i < _maxHistorySize - 1; i++)
                    tempStack.Push(_undoStack.Pop());

                _undoStack.Clear();
                while (tempStack.Count > 0)
                    _undoStack.Push(tempStack.Pop());
            }

            _redoStack.Clear();
        }

        public IFormStateMemento? Undo()
        {
            // mora postojati barem "trenutni" i "prethodni"
            if (_undoStack.Count <= 1) return null;

            // skini trenutni i prebaci ga na redo
            var current = _undoStack.Pop();
            _redoStack.Push(current);

            // prethodni je sad na vrhu undoa → to želimo da primenimo
            return _undoStack.Peek();
        }

        public IFormStateMemento? Redo()
        {
            if (!CanRedo) return null;

            var next = _redoStack.Pop();
            _undoStack.Push(next);
            return next;
        }

        public void ClearHistory()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        public IEnumerable<IFormStateMemento> GetUndoHistory()
        {
            return _undoStack.ToArray();
        }

        public IEnumerable<IFormStateMemento> GetRedoHistory()
        {
            return _redoStack.ToArray();
        }

        public IFormStateMemento? PeekLastState()
        {
            return _undoStack.Count > 0 ? _undoStack.Peek() : null;
        }

        public string GetHistoryInfo()
        {
            return $"Undo: {UndoCount}, Redo: {RedoCount}, Max: {_maxHistorySize}";
        }
    }
}
