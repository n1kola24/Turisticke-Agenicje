using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns
{
    /// <summary>
    /// Command Pattern - Abstract command for clients
    /// Encapsulates client-related operations for undo/redo functionality
    /// </summary>
    public abstract class ClientCommand : ICommand
    {
        protected readonly ClientRepository _clientRepository;
        protected Client? _client;
        protected bool _isExecuted = false;

        protected ClientCommand(ClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        /// <summary>
        /// Executes the command
        /// </summary>
        public abstract Task<bool> ExecuteAsync();

        /// <summary>
        /// Undoes the command (undo)
        /// </summary>
        public abstract Task<bool> UndoAsync();

        /// <summary>
        /// Checks if the command has been executed
        /// </summary>
        public bool IsExecuted => _isExecuted;

        /// <summary>
        /// Gets the client associated with the command
        /// </summary>
        public Client? GetClient() => _client;
    }

    /// <summary>
    /// Concrete command for adding a client
    /// </summary>
    public class AddClientCommand : ClientCommand
    {
        public AddClientCommand(ClientRepository clientRepository, Client client)
            : base(clientRepository)
        {
            _client = client;
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _client == null)
                    return false;

                // Add client to the database
                var savedClient = await _clientRepository.AddAsync(_client);
                _client.Id = savedClient.Id;
                _isExecuted = true;

                Console.WriteLine($"✅ Client #{_client.Id} successfully added.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error adding client: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _client == null)
                    return false;

                // Delete client from the database
                var success = await _clientRepository.DeleteAsync(_client.Id);
                if (success)
                {
                    _isExecuted = false;
                    Console.WriteLine($"↩️ Client #{_client.Id} addition undone.");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error undoing client addition: {ex.Message}");
                return false;
            }
        }
    }

    /// <summary>
    /// Concrete command for editing a client
    /// </summary>
    public class EditClientCommand : ClientCommand
    {
        private readonly Client _updatedClient;
        private Client? _backupClient;

        public EditClientCommand(ClientRepository clientRepository, Client originalClient, Client updatedClient)
            : base(clientRepository)
        {
            _client = originalClient;
            _updatedClient = updatedClient;
            _backupClient = CloneClient(originalClient);
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _client == null)
                    return false;

                // Update client
                CopyClientData(_updatedClient, _client);

                // Update in the database
                await _clientRepository.UpdateAsync(_client);
                _isExecuted = true;

                Console.WriteLine($"✏️ Client #{_client.Id} successfully updated.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error updating client: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _client == null || _backupClient == null)
                    return false;

                // Restore original client data
                CopyClientData(_backupClient, _client);

                // Update in the database
                await _clientRepository.UpdateAsync(_client);
                _isExecuted = false;

                Console.WriteLine($"↩️ Client #{_client.Id} update undone.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error undoing client update: {ex.Message}");
                return false;
            }
        }

        private Client CloneClient(Client original)
        {
            return new Client
            {
                Id = original.Id,
                Ime = original.Ime,
                Prezime = original.Prezime,
                BrojPasosa = original.BrojPasosa,
                DatumRodjenja = original.DatumRodjenja,
                Email = original.Email,
                BrojTelefona = original.BrojTelefona
            };
        }

        private void CopyClientData(Client source, Client target)
        {
            target.Ime = source.Ime;
            target.Prezime = source.Prezime;
            target.BrojPasosa = source.BrojPasosa;
            target.DatumRodjenja = source.DatumRodjenja;
            target.Email = source.Email;
            target.BrojTelefona = source.BrojTelefona;
        }
    }

    /// <summary>
    /// Concrete command for deleting a client
    /// </summary>
    public class DeleteClientCommand : ClientCommand
    {
        private Client? _backupClient;

        public DeleteClientCommand(ClientRepository clientRepository, Client client)
            : base(clientRepository)
        {
            _client = client;
            _backupClient = CloneClient(client);
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _client == null)
                    return false;

                // Delete client from the database
                var success = await _clientRepository.DeleteAsync(_client.Id);
                if (success)
                {
                    _isExecuted = true;
                    Console.WriteLine($"🗑️ Client #{_client.Id} successfully deleted.");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error deleting client: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _backupClient == null)
                    return false;

                // Restore client to the database
                var restoredClient = await _clientRepository.AddAsync(_backupClient);
                _client = restoredClient;
                _isExecuted = false;

                Console.WriteLine($"↩️ Client #{_client.Id} deletion undone.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error undoing client deletion: {ex.Message}");
                return false;
            }
        }

        private Client CloneClient(Client original)
        {
            return new Client
            {
                Id = 0, // New ID will be assigned upon restoration
                Ime = original.Ime,
                Prezime = original.Prezime,
                BrojPasosa = original.BrojPasosa,
                DatumRodjenja = original.DatumRodjenja,
                Email = original.Email,
                BrojTelefona = original.BrojTelefona
            };
        }
    }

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