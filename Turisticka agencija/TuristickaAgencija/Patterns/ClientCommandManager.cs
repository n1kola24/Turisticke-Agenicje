using System.Collections.Generic;
using System.Threading.Tasks;

namespace TuristickaAgencija.Patterns
{
    /// <summary>
    /// Command manager for managing client-related commands.
    /// </summary>
    public class ClientCommandManager
    {
        private readonly Stack<ICommand> _undoStack;
        private readonly Stack<ICommand> _redoStack;

        public ClientCommandManager()
        {
            _undoStack = new Stack<ICommand>();
            _redoStack = new Stack<ICommand>();
        }

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public int ExecutedCommandsCount => _undoStack.Count;
        public int UndoneCommandsCount => _redoStack.Count;

        public async Task<bool> ExecuteCommandAsync(ICommand command)
        {
            if (command == null) return false;

            var success = await command.ExecuteAsync();
            if (success)
            {
                _undoStack.Push(command);
                _redoStack.Clear(); // Clear redo stack after a new command
            }

            return success;
        }

        public async Task<bool> UndoAsync()
        {
            if (!CanUndo) return false;

            var command = _undoStack.Pop();
            var success = await command.UndoAsync();
            if (success)
            {
                _redoStack.Push(command);
            }

            return success;
        }

        public async Task<bool> RedoAsync()
        {
            if (!CanRedo) return false;

            var command = _redoStack.Pop();
            var success = await command.ExecuteAsync();
            if (success)
            {
                _undoStack.Push(command);
            }

            return success;
        }
    }
}