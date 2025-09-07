using System.Threading.Tasks;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Patterns
{
    public class AddClientFacadeCommand : ICommand
    {
        private readonly ITravelAgencyFacade _facade;
        private Client _client;
        private int _createdId;

        public AddClientFacadeCommand(ITravelAgencyFacade facade, Client client)
        {
            _facade = facade;
            _client = client;
        }

        public async Task<bool> ExecuteAsync()
        {
            var saved = await _facade.AddClientAsync(_client);
            _createdId = saved.Id;
            _client.Id = saved.Id;
            return true;
        }

        public async Task<bool> UndoAsync()
        {
            if (_createdId <= 0) return false;
            return await _facade.DeleteClientAsync(_createdId);
        }
    }

    public class EditClientFacadeCommand : ICommand
    {
        private readonly ITravelAgencyFacade _facade;
        private readonly Client _before;
        private readonly Client _after;

        public EditClientFacadeCommand(ITravelAgencyFacade facade, Client before, Client after)
        {
            _facade = facade;
            _before = before;
            _after = after;
        }

        public async Task<bool> ExecuteAsync()
        {
            await _facade.UpdateClientAsync(_after);
            return true;
        }

        public async Task<bool> UndoAsync()
        {
            await _facade.UpdateClientAsync(_before);
            return true;
        }
    }

    public class DeleteClientFacadeCommand : ICommand
    {
        private readonly ITravelAgencyFacade _facade;
        private Client _deleted;

        public DeleteClientFacadeCommand(ITravelAgencyFacade facade, Client toDelete)
        {
            _facade = facade;
            _deleted = toDelete;
        }

        public async Task<bool> ExecuteAsync()
        {
            return await _facade.DeleteClientAsync(_deleted.Id);
        }

        public async Task<bool> UndoAsync()
        {
            var restored = await _facade.AddClientAsync(_deleted);
            _deleted.Id = restored.Id;
            return true;
        }
    }
}