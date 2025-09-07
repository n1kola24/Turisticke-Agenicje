using System.Threading.Tasks;

namespace TuristickaAgencija.Patterns
{
    /// <summary>
    /// Interface for commands to support undo/redo functionality.
    /// </summary>
    public interface ICommand
    {
        Task<bool> ExecuteAsync();
        Task<bool> UndoAsync();
    }
}