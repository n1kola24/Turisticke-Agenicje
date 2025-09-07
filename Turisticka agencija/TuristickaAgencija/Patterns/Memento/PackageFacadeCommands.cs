using System.Threading.Tasks;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Patterns
{
    public class AddPackageFacadeCommand : ICommand
    {
        private readonly ITravelAgencyFacade _facade;
        private Package _package;

        public AddPackageFacadeCommand(ITravelAgencyFacade facade, Package package)
        {
            _facade = facade;
            _package = package;
        }

        public async Task<bool> ExecuteAsync()
        {
            var saved = await _facade.AddPackageAsync(_package);
            _package.Id = saved.Id;
            return true;
        }

        public async Task<bool> UndoAsync()
        {
            if (_package.Id <= 0) return false;
            return await _facade.DeletePackageAsync(_package.Id);
        }
    }

    public class UpdatePackageFacadeCommand : ICommand
    {
        private readonly ITravelAgencyFacade _facade;
        private readonly Package _before;
        private readonly Package _after;

        public UpdatePackageFacadeCommand(ITravelAgencyFacade facade, Package before, Package after)
        {
            _facade = facade;
            _before = before;
            _after = after;
        }

        public async Task<bool> ExecuteAsync()
        {
            await _facade.UpdatePackageAsync(_after);
            return true;
        }

        public async Task<bool> UndoAsync()
        {
            await _facade.UpdatePackageAsync(_before);
            return true;
        }
    }

    public class RemovePackageFacadeCommand : ICommand
    {
        private readonly ITravelAgencyFacade _facade;
        private Package _deleted;

        public RemovePackageFacadeCommand(ITravelAgencyFacade facade, Package toDelete)
        {
            _facade = facade;
            _deleted = toDelete;
        }

        public async Task<bool> ExecuteAsync()
        {
            return await _facade.DeletePackageAsync(_deleted.Id);
        }

        public async Task<bool> UndoAsync()
        {
            var restored = await _facade.AddPackageAsync(_deleted);
            _deleted.Id = restored.Id;
            return true;
        }
    }
}