using TuristickaAgencija.Models;
using TuristickaAgencija.DataAccess;

namespace TuristickaAgencija.Patterns
{
    /// <summary>
    /// Command Pattern - Apstraktna komanda za rezervacije
    /// Omogućava enkapsulaciju zahteva kao objekat, omogućavajući undo/redo funkcionalnosti
    /// </summary>
    public abstract class ReservationCommand
    {
        protected readonly ReservationRepository _reservationRepository;
        protected Reservation? _reservation;
        protected bool _isExecuted = false;

        protected ReservationCommand(ReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }

        /// <summary>
        /// Izvršava komandu
        /// </summary>
        public abstract Task<bool> ExecuteAsync();

        /// <summary>
        /// Poništava komandu (undo)
        /// </summary>
        public abstract Task<bool> UndoAsync();

        /// <summary>
        /// Proverava da li je komanda izvršena
        /// </summary>
        public bool IsExecuted => _isExecuted;

        /// <summary>
        /// Dobija rezervaciju povezanu sa komandom
        /// </summary>
        public Reservation? GetReservation() => _reservation;
    }

    /// <summary>
    /// Konkretna komanda za dodavanje rezervacije
    /// </summary>
    public class AddReservationCommand : ReservationCommand
    {
        public AddReservationCommand(ReservationRepository reservationRepository, Reservation reservation)
            : base(reservationRepository)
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
                var savedReservation = await _reservationRepository.AddAsync(_reservation);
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
                var success = await _reservationRepository.DeleteAsync(_reservation.Id);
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

    /// <summary>
    /// Konkretna komanda za brisanje rezervacije
    /// </summary>
    public class RemoveReservationCommand : ReservationCommand
    {
        private Reservation? _backupReservation;

        public RemoveReservationCommand(ReservationRepository reservationRepository, Reservation reservation)
            : base(reservationRepository)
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
                var success = await _reservationRepository.DeleteAsync(_reservation.Id);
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
                var restoredReservation = await _reservationRepository.AddAsync(_backupReservation);
                _reservation = restoredReservation;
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

    /// <summary>
    /// Konkretna komanda za otkazivanje rezervacije
    /// </summary>
    public class CancelReservationCommand : ReservationCommand
    {
        private readonly string _razlogOtkazivanja;
        private string? _prethodniStatus;
        private DateTime? _prethodniDatumOtkazivanja;
        private string? _prethodniRazlogOtkazivanja;

        public CancelReservationCommand(ReservationRepository reservationRepository, Reservation reservation, string razlogOtkazivanja = "")
            : base(reservationRepository)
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
                await _reservationRepository.UpdateAsync(_reservation);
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
                await _reservationRepository.UpdateAsync(_reservation);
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

    /// <summary>
    /// Konkretna komanda za ažuriranje rezervacije
    /// </summary>
    public class UpdateReservationCommand : ReservationCommand
    {
        private readonly Reservation _updatedReservation;
        private Reservation? _backupReservation;

        public UpdateReservationCommand(ReservationRepository reservationRepository, Reservation originalReservation, Reservation updatedReservation)
            : base(reservationRepository)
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
                await _reservationRepository.UpdateAsync(_reservation);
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
                await _reservationRepository.UpdateAsync(_reservation);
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

    /// <summary>
    /// Invoker - Upravlja komandama i omogućava undo/redo funkcionalnosti
    /// </summary>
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

        /// <summary>
        /// Izvršava komandu i dodaje je u istoriju
        /// </summary>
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

        /// <summary>
        /// Poništava poslednju komandu (undo)
        /// </summary>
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

        /// <summary>
        /// Ponovo izvršava poništenu komandu (redo)
        /// </summary>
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

        /// <summary>
        /// Proverava da li je moguć undo
        /// </summary>
        public bool CanUndo => _executedCommands.Count > 0;

        /// <summary>
        /// Proverava da li je moguć redo
        /// </summary>
        public bool CanRedo => _undoneCommands.Count > 0;

        /// <summary>
        /// Briše svu istoriju komandi
        /// </summary>
        public void ClearHistory()
        {
            _executedCommands.Clear();
            _undoneCommands.Clear();
            Console.WriteLine("🧹 Istorija komandi je obrisana.");
        }

        /// <summary>
        /// Dobija broj izvršenih komandi u istoriji
        /// </summary>
        public int ExecutedCommandsCount => _executedCommands.Count;

        /// <summary>
        /// Dobija broj poništenih komandi u istoriji
        /// </summary>
        public int UndoneCommandsCount => _undoneCommands.Count;
    }
}
