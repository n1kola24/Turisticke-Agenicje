using TuristickaAgencija.Models;
using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Patterns
{
    public abstract class ReservationCommand
    {
        protected readonly ITravelAgencyFacade _facade;
        protected Reservation? _reservation;
        protected bool _isExecuted = false;

        protected ReservationCommand(ITravelAgencyFacade facade)
        {
            _facade = facade;
        }
        public abstract Task<bool> ExecuteAsync();

        public abstract Task<bool> UndoAsync();

        public bool IsExecuted => _isExecuted;

        public Reservation? GetReservation() => _reservation;
    }

    public class AddReservationCommand : ReservationCommand
    {
        public AddReservationCommand(ITravelAgencyFacade facade, Reservation reservation)
            : base(facade)
        {
            _reservation = reservation;
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _reservation == null)
                    return false;

                // Dodaj rezervaciju u bazu
                var savedReservation = await _facade.AddReservationAsync(_reservation);
                _reservation.Id = savedReservation.Id;
                _isExecuted = true;

                Console.WriteLine($"✅ Rezervacija #{_reservation.Id} je uspešno kreirana.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri kreiranju rezervacije: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _reservation == null)
                    return false;

                // Obriši rezervaciju iz baze
                var success = await _facade.DeleteReservationAsync(_reservation.Id);
                if (success)
                {
                    _isExecuted = false;
                    Console.WriteLine($"↩️ Rezervacija #{_reservation.Id} je poništena (undo).");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri poništavanju rezervacije: {ex.Message}");
                return false;
            }
        }
    }

    public class RemoveReservationCommand : ReservationCommand
    {
        private Reservation? _backupReservation;

        public RemoveReservationCommand(ITravelAgencyFacade facade, Reservation reservation)
            : base(facade)
        {
            _reservation = reservation;
            // Sačuvaj backup rezervacije za undo
            _backupReservation = CloneReservation(reservation);
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _reservation == null)
                    return false;

                // Obriši rezervaciju iz baze
                var success = await _facade.DeleteReservationAsync(_reservation.Id);
                if (success)
                {
                    _isExecuted = true;
                    Console.WriteLine($"🗑️ Rezervacija #{_reservation.Id} je uspešno obrisana.");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri brisanju rezervacije: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _backupReservation == null)
                    return false;

                // Vrati rezervaciju u bazu
                // Postavi ID na 0 jer će baza generisati novi ID za vraćenu rezervaciju
                _backupReservation.Id = 0;
                var restoredReservation = await _facade.AddReservationAsync(_backupReservation);
                _reservation = restoredReservation; // Ažuriraj _reservation sa novim ID-em
                _isExecuted = false;

                Console.WriteLine($"↩️ Rezervacija #{_reservation.Id} je vraćena (undo).");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri vraćanju rezervacije: {ex.Message}");
                return false;
            }
        }

        private Reservation CloneReservation(Reservation original)
        {
            return new Reservation
            {
                Id = 0, // Novi ID će biti dodeljen pri vraćanju
                ClientId = original.ClientId,
                PackageId = original.PackageId,
                DatumRezervacije = original.DatumRezervacije,
                DatumPutovanja = original.DatumPutovanja,
                BrojPutnika = original.BrojPutnika,
                UkupnaCena = original.UkupnaCena,
                Status = original.Status,
                Napomene = original.Napomene,
                DatumOtkazivanja = original.DatumOtkazivanja,
                RazlogOtkazivanja = original.RazlogOtkazivanja
            };
        }
    }

    public class CancelReservationCommand : ReservationCommand
    {
        private readonly string _razlogOtkazivanja;
        private string? _prethodniStatus;
        private DateTime? _prethodniDatumOtkazivanja;
        private string? _prethodniRazlogOtkazivanja;

        public CancelReservationCommand(ITravelAgencyFacade facade, Reservation reservation, string razlogOtkazivanja = "")
            : base(facade)
        {
            _reservation = reservation;
            _razlogOtkazivanja = razlogOtkazivanja;
            
            // Sačuvaj prethodne vrednosti za undo
            _prethodniStatus = reservation.Status;
            _prethodniDatumOtkazivanja = reservation.DatumOtkazivanja;
            _prethodniRazlogOtkazivanja = reservation.RazlogOtkazivanja;
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _reservation == null)
                    return false;

                // Otkaži rezervaciju
                _reservation.CancelReservation(_razlogOtkazivanja);
                
                // Ažuriraj u bazi
                await _facade.UpdateReservationAsync(_reservation);
                _isExecuted = true;

                Console.WriteLine($"❌ Rezervacija #{_reservation.Id} je otkazana. Razlog: {_razlogOtkazivanja}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri otkazivanju rezervacije: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _reservation == null)
                    return false;

                // Vrati prethodne vrednosti
                _reservation.Status = _prethodniStatus ?? "Aktivna";
                _reservation.DatumOtkazivanja = _prethodniDatumOtkazivanja;
                _reservation.RazlogOtkazivanja = _prethodniRazlogOtkazivanja ?? "";

                // Ažuriraj u bazi
                await _facade.UpdateReservationAsync(_reservation);
                _isExecuted = false;

                Console.WriteLine($"↩️ Otkazivanje rezervacije #{_reservation.Id} je poništeno.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri poništavanju otkazivanja: {ex.Message}");
                return false;
            }
        }
    }

    public class UpdateReservationCommand : ReservationCommand
    {
        private readonly Reservation _updatedReservation;
        private Reservation? _backupReservation;

        public UpdateReservationCommand(ITravelAgencyFacade facade, Reservation originalReservation, Reservation updatedReservation)
            : base(facade)
        {
            _reservation = originalReservation;
            _updatedReservation = updatedReservation;
            _backupReservation = CloneReservation(originalReservation);
        }

        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (_isExecuted || _reservation == null)
                    return false;

                // Ažuriraj rezervaciju
                CopyReservationData(_updatedReservation, _reservation);
                
                // Ažuriraj u bazi
                await _facade.UpdateReservationAsync(_reservation);
                _isExecuted = true;

                Console.WriteLine($"✏️ Rezervacija #{_reservation.Id} je uspešno ažurirana.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri ažuriranju rezervacije: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _reservation == null || _backupReservation == null)
                    return false;

                // Vrati originalne vrednosti
                CopyReservationData(_backupReservation, _reservation);
                
                // Ažuriraj u bazi
                await _facade.UpdateReservationAsync(_reservation);
                _isExecuted = false;

                Console.WriteLine($"↩️ Ažuriranje rezervacije #{_reservation.Id} je poništeno.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri poništavanju ažuriranja: {ex.Message}");
                return false;
            }
        }

        private Reservation CloneReservation(Reservation original)
        {
            return new Reservation
            {
                Id = original.Id,
                ClientId = original.ClientId,
                PackageId = original.PackageId,
                DatumRezervacije = original.DatumRezervacije,
                DatumPutovanja = original.DatumPutovanja,
                BrojPutnika = original.BrojPutnika,
                UkupnaCena = original.UkupnaCena,
                Status = original.Status,
                Napomene = original.Napomene,
                DatumOtkazivanja = original.DatumOtkazivanja,
                RazlogOtkazivanja = original.RazlogOtkazivanja
            };
        }

        private void CopyReservationData(Reservation source, Reservation target)
        {
            target.ClientId = source.ClientId;
            target.PackageId = source.PackageId;
            target.DatumRezervacije = source.DatumRezervacije;
            target.DatumPutovanja = source.DatumPutovanja;
            target.BrojPutnika = source.BrojPutnika;
            target.UkupnaCena = source.UkupnaCena;
            target.Status = source.Status;
            target.Napomene = source.Napomene;
        }
    }

    public class ReservationCommandManager
    {
        private readonly Stack<ReservationCommand> _executedCommands;
        private readonly Stack<ReservationCommand> _undoneCommands;
        private readonly int _maxHistorySize;

        public ReservationCommandManager(int maxHistorySize = 50)
        {
            _executedCommands = new Stack<ReservationCommand>();
            _undoneCommands = new Stack<ReservationCommand>();
            _maxHistorySize = maxHistorySize;
        }

        public async Task<bool> ExecuteCommandAsync(ReservationCommand command)
        {
            try
            {
                var success = await command.ExecuteAsync();
                if (success)
                {
                    _executedCommands.Push(command);
                    _undoneCommands.Clear(); // Obriši redo istoriju

                    // Ograniči veličinu istorije
                    if (_executedCommands.Count > _maxHistorySize)
                    {
                        var commandsToKeep = new Stack<ReservationCommand>();
                        for (int i = 0; i < _maxHistorySize; i++)
                        {
                            if (_executedCommands.Count > 0)
                                commandsToKeep.Push(_executedCommands.Pop());
                        }
                        _executedCommands.Clear();
                        while (commandsToKeep.Count > 0)
                        {
                            _executedCommands.Push(commandsToKeep.Pop());
                        }
                    }
                }
                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri izvršavanju komande: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UndoAsync()
        {
            try
            {
                if (_executedCommands.Count == 0)
                {
                    Console.WriteLine("ℹ️ Nema komandi za poništavanje.");
                    return false;
                }

                var command = _executedCommands.Pop();
                var success = await command.UndoAsync();
                
                if (success)
                {
                    _undoneCommands.Push(command);
                }
                else
                {
                    _executedCommands.Push(command); // Vrati komandu ako undo nije uspešan
                }

                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri poništavanju komande: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RedoAsync()
        {
            try
            {
                if (_undoneCommands.Count == 0)
                {
                    Console.WriteLine("ℹ️ Nema komandi za ponavljanje.");
                    return false;
                }

                var command = _undoneCommands.Pop();
                var success = await command.ExecuteAsync();
                
                if (success)
                {
                    _executedCommands.Push(command);
                }
                else
                {
                    _undoneCommands.Push(command); // Vrati komandu ako redo nije uspešan
                }

                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri ponavljanju komande: {ex.Message}");
                return false;
            }
        }

        public bool CanUndo => _executedCommands.Count > 0;

        public bool CanRedo => _undoneCommands.Count > 0;

        public void ClearHistory()
        {
            _executedCommands.Clear();
            _undoneCommands.Clear();
            Console.WriteLine("🧹 Istorija komandi je obrisana.");
        }

        public int ExecutedCommandsCount => _executedCommands.Count;

        public int UndoneCommandsCount => _undoneCommands.Count;
    }

    public class RecordAddReservationCommand : ReservationCommand
    {
        // First execution just records the already-performed add (by form)
        private bool _firstExecutionRecorded = false;

        public RecordAddReservationCommand(ITravelAgencyFacade facade, Reservation reservation)
            : base(facade)
        {
            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
        }

        // First time: record-only. After Undo: re-insert on Redo.
        public override async Task<bool> ExecuteAsync()
        {
            if (_reservation == null) return false;

            // Initial push to history (the form already saved it)
            if (!_firstExecutionRecorded)
            {
                _firstExecutionRecorded = true;
                _isExecuted = true;
                return true;
            }

            // Redo after Undo -> re-insert
            if (_isExecuted) return false;

            try
            {
                var toInsert = CloneForInsert(_reservation); // Id=0 for insert
                var saved = await _facade.AddReservationAsync(toInsert);

                // Update tracked reservation with new Id (and any DB-side defaults)
                _reservation.Id = saved.Id;
                _reservation.DatumRezervacije = saved.DatumRezervacije;
                _reservation.DatumPutovanja = saved.DatumPutovanja;
                _reservation.Status = saved.Status;

                _isExecuted = true;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri Redo (ponovnom dodavanju) rezervacije: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> UndoAsync()
        {
            try
            {
                if (!_isExecuted || _reservation == null) return false;

                var success = await _facade.DeleteReservationAsync(_reservation.Id);
                if (success)
                {
                    _isExecuted = false;
                    Console.WriteLine($"↩️ Undo: obrisana upravo dodata rezervacija #{_reservation.Id}.");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Greška pri Undo dodate rezervacije: {ex.Message}");
                return false;
            }
        }

        private static Reservation CloneForInsert(Reservation r)
        {
            return new Reservation
            {
                Id = 0,
                ClientId = r.ClientId,
                PackageId = r.PackageId,
                DatumRezervacije = r.DatumRezervacije,
                DatumPutovanja = r.DatumPutovanja,
                BrojPutnika = r.BrojPutnika,
                UkupnaCena = r.UkupnaCena,
                Status = r.Status,
                Napomene = r.Napomene
            };
        }
    }
}
