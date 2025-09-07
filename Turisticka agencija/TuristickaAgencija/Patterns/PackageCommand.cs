using TuristickaAgencija.Models;
using TuristickaAgencija.DataAccess;

namespace TuristickaAgencija.Patterns
{
    /// <summary>
    /// Command Pattern - Abstract command for packages
    /// </summary>
    public abstract class PackageCommand
    {
        protected readonly PackageRepository _packageRepository;
        protected Package? _package;
        protected bool _isExecuted = false;

        protected PackageCommand(PackageRepository packageRepository)
        {
            _packageRepository = packageRepository;
        }

        public abstract Task<bool> ExecuteAsync();
        public abstract Task<bool> UndoAsync();

        public bool IsExecuted => _isExecuted;
        public Package? GetPackage() => _package;
    }

    /// <summary>
    /// Command for adding a package
    /// </summary>
    public class AddPackageCommand : PackageCommand
    {
        public AddPackageCommand(PackageRepository packageRepository, Package package)
            : base(packageRepository)
        {
            _package = package;
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _package == null)
                    return false;

                var savedPackage = await _packageRepository.AddAsync(_package);
                _package.Id = savedPackage.Id;
                _isExecuted = true;

                Console.WriteLine($"✅ Package #{_package.Id} successfully added.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error adding package: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _package == null)
                    return false;

                var success = await _packageRepository.DeleteAsync(_package.Id);
                if (success)
                {
                    _isExecuted = false;
                    Console.WriteLine($"↩️ Package #{_package.Id} addition undone.");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error undoing package addition: {ex.Message}");
                return false;
            }
        }
    }

    /// <summary>
    /// Command for removing a package
    /// </summary>
    public class RemovePackageCommand : PackageCommand
    {
        public RemovePackageCommand(PackageRepository packageRepository, Package package)
            : base(packageRepository)
        {
            _package = package;
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _package == null)
                    return false;

                var success = await _packageRepository.DeleteAsync(_package.Id);
                if (success)
                {
                    _isExecuted = true;
                    Console.WriteLine($"🗑️ Package #{_package.Id} successfully removed.");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error removing package: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _package == null)
                    return false;

                var restoredPackage = await _packageRepository.AddAsync(_package);
                if (restoredPackage != null)
                {
                    _isExecuted = false;
                    Console.WriteLine($"↩️ Package #{_package.Id} removal undone.");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error undoing package removal: {ex.Message}");
                return false;
            }
        }
    }

    /// <summary>
    /// Command for updating a package
    /// </summary>
    public class UpdatePackageCommand : PackageCommand
    {
        private readonly Package _updatedPackage;

        public UpdatePackageCommand(PackageRepository packageRepository, Package originalPackage, Package updatedPackage)
            : base(packageRepository)
        {
            _package = originalPackage;
            _updatedPackage = updatedPackage;
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _package == null)
                    return false;

                CopyPackageData(_updatedPackage, _package);
                await _packageRepository.UpdateAsync(_package);
                _isExecuted = true;

                Console.WriteLine($"✏️ Package #{_package.Id} successfully updated.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error updating package: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _package == null)
                    return false;

                Console.WriteLine($"↩️ Undo is not supported for updates without cloning.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error undoing package update: {ex.Message}");
                return false;
            }
        }

        private void CopyPackageData(Package source, Package target)
        {
            target.Naziv = source.Naziv;
            target.Cena = source.Cena;
            target.VrstaPaketa = source.VrstaPaketa;
            target.Opis = source.Opis;
            target.Destinacija = source.Destinacija;
            target.TipPrevoza = source.TipPrevoza;
            target.BrojDana = source.BrojDana;
            target.Aktivan = source.Aktivan;
        }
    }

    /// <summary>
    /// Invoker - Manages commands and enables undo/redo functionality
    /// </summary>
    public class PackageCommandManager
    {
        private readonly Stack<PackageCommand> _executedCommands;
        private readonly Stack<PackageCommand> _undoneCommands;
        private readonly int _maxHistorySize;

        public PackageCommandManager(int maxHistorySize = 50)
        {
            _executedCommands = new Stack<PackageCommand>();
            _undoneCommands = new Stack<PackageCommand>();
            _maxHistorySize = maxHistorySize;
        }

        public async Task<bool> ExecuteCommandAsync(PackageCommand command)
        {
            try
            {
                var success = await command.ExecuteAsync();
                if (success)
                {
                    _executedCommands.Push(command);
                    _undoneCommands.Clear();

                    if (_executedCommands.Count > _maxHistorySize)
                    {
                        _executedCommands.TrimExcess();
                    }
                }
                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error executing command: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UndoAsync()
        {
            if (_executedCommands.Count == 0) return false;

            var command = _executedCommands.Pop();
            var success = await command.UndoAsync();
            if (success) _undoneCommands.Push(command);

            return success;
        }

        public async Task<bool> RedoAsync()
        {
            if (_undoneCommands.Count == 0) return false;

            var command = _undoneCommands.Pop();
            var success = await command.ExecuteAsync();
            if (success) _executedCommands.Push(command);

            return success;
        }

        public bool CanUndo => _executedCommands.Count > 0;
        public bool CanRedo => _undoneCommands.Count > 0;
        public int ExecutedCommandsCount => _executedCommands.Count;
        public int UndoneCommandsCount => _undoneCommands.Count;
    }
}