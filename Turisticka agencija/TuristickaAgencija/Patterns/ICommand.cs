using System.Threading.Tasks;

namespace TuristickaAgencija.Patterns
{
    public interface ICommand
    {
        Task<bool> ExecuteAsync();
        Task<bool> UndoAsync();
    }
}