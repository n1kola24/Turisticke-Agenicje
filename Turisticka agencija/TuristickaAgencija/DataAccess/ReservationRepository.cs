using System.Linq.Expressions;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.DataAccess
{
    /// <summary>
    /// Repository implementacija za Reservation model
    /// </summary>
    public class ReservationRepository : BaseRepository<Reservation>
    {
        public ReservationRepository(IDatabaseConnection dbConnection) 
            : base(dbConnection, "Reservations")
        {
        }

        public override async Task<Reservation?> GetByIdAsync(int id)
        {
            try
            {
                var sql = $@"SELECT r.*, c.Ime, c.Prezime, c.Email, c.BrojTelefona,
                            p.Naziv as PaketNaziv, p.VrstaPaketa, p.Destinacija, p.Cena as PaketCena
                            FROM {_tableName} r
                            INNER JOIN Clients c ON r.ClientId = c.Id
                            INNER JOIN Packages p ON r.PackageId = p.Id
                            WHERE r.Id = {GetParameterPrefix()}id";
                            
                var parameters = new Dictionary<string, object> { { "id", id } };
                
                var results = await ExecuteQueryAsync(sql, parameters);
                var result = results.FirstOrDefault();
                
                return result != null ? MapToReservation(result) : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting reservation by id: {ex.Message}");
                return null;
            }
        }

        public override async Task<IEnumerable<Reservation>> GetAllAsync()
        {
            try
            {
                await CreateTableIfNotExistsAsync();
                
                var sql = $@"SELECT r.*, c.Ime, c.Prezime, c.Email, c.BrojTelefona,
                            p.Naziv as PaketNaziv, p.VrstaPaketa, p.Destinacija, p.Cena as PaketCena
                            FROM {_tableName} r
                            INNER JOIN Clients c ON r.ClientId = c.Id
                            INNER JOIN Packages p ON r.PackageId = p.Id
                            ORDER BY r.DatumRezervacije DESC";
                            
                var results = await ExecuteQueryAsync(sql);
                
                return results.Select(MapToReservation).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting all reservations: {ex.Message}");
                return new List<Reservation>();
            }
        }

        public override async Task<IEnumerable<Reservation>> FindAsync(Expression<Func<Reservation, bool>> predicate)
        {
            // Za sada vraćamo sve pa filtriramo u memoriji
            var allReservations = await GetAllAsync();
            return allReservations.Where(predicate.Compile());
        }

        public override async Task<Reservation> AddAsync(Reservation reservation)
        {
            try
            {
                await CreateTableIfNotExistsAsync();

                var sql = $@"INSERT INTO {_tableName} 
                            (ClientId, PackageId, DatumRezervacije, DatumPutovanja, BrojPutnika, UkupnaCena, Status, Napomene) 
                            VALUES ({GetParameterPrefix()}clientId, {GetParameterPrefix()}packageId, 
                                    {GetParameterPrefix()}datum, {GetParameterPrefix()}datumPutovanja, 
                                    {GetParameterPrefix()}putnici, {GetParameterPrefix()}cena, 
                                    {GetParameterPrefix()}status, {GetParameterPrefix()}napomene)";

                if (reservation.DatumPutovanja == default)
                    throw new ArgumentException("DatumPutovanja must be set before adding a reservation.");

                var parameters = new Dictionary<string, object>
                {
                    { "clientId", reservation.ClientId },
                    { "packageId", reservation.PackageId },
                    { "datum", reservation.DatumRezervacije.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "datumPutovanja", reservation.DatumPutovanja.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "putnici", reservation.BrojPutnika },
                    { "cena", reservation.UkupnaCena },
                    { "status", reservation.Status },
                    { "napomene", reservation.Napomene ?? "" }
                };

                // Execute insert and read new ID on the SAME connection (critical for MySQL)
                var newId = await ExecuteInsertAndGetIdAsync(sql, parameters);
                reservation.Id = newId;

                return reservation;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding reservation: {ex.Message}");
                throw;
            }
        }

        public override async Task<Reservation> UpdateAsync(Reservation reservation)
        {
            try
            {
                var sql = $@"UPDATE {_tableName} SET 
                            ClientId = {GetParameterPrefix()}clientId, 
                            PackageId = {GetParameterPrefix()}packageId, 
                            DatumRezervacije = {GetParameterPrefix()}datum, 
                            DatumPutovanja = {GetParameterPrefix()}datumPutovanja, 
                            BrojPutnika = {GetParameterPrefix()}putnici, 
                            UkupnaCena = {GetParameterPrefix()}cena, 
                            Status = {GetParameterPrefix()}status, 
                            Napomene = {GetParameterPrefix()}napomene
                            WHERE Id = {GetParameterPrefix()}id";

                var parameters = new Dictionary<string, object>
                {
                    { "clientId", reservation.ClientId },
                    { "packageId", reservation.PackageId },
                    { "datum", reservation.DatumRezervacije.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "datumPutovanja", reservation.DatumPutovanja.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "putnici", reservation.BrojPutnika },
                    { "cena", reservation.UkupnaCena },
                    { "status", reservation.Status },
                    { "napomene", reservation.Napomene ?? "" },
                    { "id", reservation.Id }
                };

                await ExecuteNonQueryAsync(sql, parameters);
                return reservation;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating reservation: {ex.Message}");
                throw;
            }
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var sql = $"DELETE FROM {_tableName} WHERE Id = {GetParameterPrefix()}id";
                var parameters = new Dictionary<string, object> { { "id", id } };
                
                var rowsAffected = await ExecuteNonQueryAsync(sql, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting reservation: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> DeleteAsync(Reservation reservation)
        {
            return await DeleteAsync(reservation.Id);
        }

        protected override async Task CreateTableIfNotExistsAsync()
        {
            try
            {
                var sql = _dbConnection.DatabaseType == DatabaseType.SQLite
                    ? @"
                        CREATE TABLE IF NOT EXISTS Reservations (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            ClientId INTEGER NOT NULL,
                            PackageId INTEGER NOT NULL,
                            DatumRezervacije TEXT DEFAULT CURRENT_TIMESTAMP,
                            DatumPutovanja TEXT NOT NULL,
                            BrojPutnika INTEGER DEFAULT 1,
                            UkupnaCena REAL NOT NULL,
                            Status TEXT DEFAULT 'Aktivna',
                            Napomene TEXT,
                            DatumOtkazivanja TEXT,
                            RazlogOtkazivanja TEXT,
                            FOREIGN KEY (ClientId) REFERENCES Clients(Id),
                            FOREIGN KEY (PackageId) REFERENCES Packages(Id)
                        );
                        CREATE INDEX IF NOT EXISTS idx_reservations_client ON Reservations(ClientId);
                        CREATE INDEX IF NOT EXISTS idx_reservations_package ON Reservations(PackageId);
                        CREATE INDEX IF NOT EXISTS idx_reservations_status ON Reservations(Status);
                      "
                    : @"
                        CREATE TABLE IF NOT EXISTS Reservations (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            ClientId INT NOT NULL,
                            PackageId INT NOT NULL,
                            DatumRezervacije DATETIME DEFAULT CURRENT_TIMESTAMP,
                            DatumPutovanja DATETIME NOT NULL,
                            BrojPutnika INT DEFAULT 1,
                            UkupnaCena DECIMAL(18,2) NOT NULL,
                            Status VARCHAR(30) DEFAULT 'Aktivna',
                            Napomene TEXT NULL,
                            DatumOtkazivanja DATETIME NULL,
                            RazlogOtkazivanja TEXT NULL,
                            CONSTRAINT fk_res_client FOREIGN KEY (ClientId) REFERENCES Clients(Id),
                            CONSTRAINT fk_res_package FOREIGN KEY (PackageId) REFERENCES Packages(Id)
                        ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
                        CREATE INDEX IF NOT EXISTS idx_reservations_client ON Reservations(ClientId);
                        CREATE INDEX IF NOT EXISTS idx_reservations_package ON Reservations(PackageId);
                        CREATE INDEX IF NOT EXISTS idx_reservations_status ON Reservations(Status);
                      ";

                await ExecuteNonQueryAsync(sql);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating Reservations table: {ex.Message}");
            }
        }

        /// <summary>
        /// Dobija sve rezervacije za određenog klijenta
        /// </summary>
        public async Task<IEnumerable<Reservation>> GetByClientIdAsync(int clientId)
        {
            try
            {
                var sql = $@"SELECT r.*, c.Ime, c.Prezime, c.Email, c.BrojTelefona,
                                   p.Naziv as PaketNaziv, p.VrstaPaketa, p.Destinacija, p.Cena as PaketCena
                            FROM {_tableName} r
                            INNER JOIN Clients c ON r.ClientId = c.Id
                            INNER JOIN Packages p ON r.PackageId = p.Id
                            WHERE r.ClientId = {GetParameterPrefix()}clientId
                            ORDER BY r.DatumRezervacije DESC";

                var parameters = new Dictionary<string, object> { { "clientId", clientId } };
                var results = await ExecuteQueryAsync(sql, parameters);
                
                return results.Select(MapToReservation).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting reservations by client: {ex.Message}");
                return new List<Reservation>();
            }
        }

        /// <summary>
        /// Dobija sve rezervacije za određeni paket
        /// </summary>
        public async Task<IEnumerable<Reservation>> GetByPackageIdAsync(int packageId)
        {
            try
            {
                var sql = $@"SELECT r.*, c.Ime, c.Prezime, c.Email, c.BrojTelefona,
                                   p.Naziv as PaketNaziv, p.VrstaPaketa, p.Destinacija, p.Cena as PaketCena
                            FROM {_tableName} r
                            INNER JOIN Clients c ON r.ClientId = c.Id
                            INNER JOIN Packages p ON r.PackageId = p.Id
                            WHERE r.PackageId = {GetParameterPrefix()}packageId
                            ORDER BY r.DatumRezervacije DESC";

                var parameters = new Dictionary<string, object> { { "packageId", packageId } };
                var results = await ExecuteQueryAsync(sql, parameters);
                
                return results.Select(MapToReservation).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting reservations by package: {ex.Message}");
                return new List<Reservation>();
            }
        }

        /// <summary>
        /// Pretražuje rezervacije po različitim kriterijumima
        /// </summary>
        public async Task<IEnumerable<Reservation>> SearchAsync(string searchTerm)
        {
            try
            {
                var sql = $@"SELECT r.*, c.Ime, c.Prezime, c.Email, c.BrojTelefona,
                                   p.Naziv as PaketNaziv, p.VrstaPaketa, p.Destinacija, p.Cena as PaketCena
                            FROM {_tableName} r
                            INNER JOIN Clients c ON r.ClientId = c.Id
                            INNER JOIN Packages p ON r.PackageId = p.Id
                            WHERE c.Ime LIKE {GetParameterPrefix()}search 
                               OR c.Prezime LIKE {GetParameterPrefix()}search 
                               OR p.Naziv LIKE {GetParameterPrefix()}search 
                               OR p.Destinacija LIKE {GetParameterPrefix()}search 
                               OR r.Status LIKE {GetParameterPrefix()}search
                            ORDER BY r.DatumRezervacije DESC";

                var parameters = new Dictionary<string, object> 
                { 
                    { "search", $"%{searchTerm}%" } 
                };

                var results = await ExecuteQueryAsync(sql, parameters);
                return results.Select(MapToReservation).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching reservations: {ex.Message}");
                return new List<Reservation>();
            }
        }

        /// <summary>
        /// Dobija rezervacije po statusu
        /// </summary>
        public async Task<IEnumerable<Reservation>> GetByStatusAsync(string status)
        {
            try
            {
                var sql = $@"SELECT r.*, c.Ime, c.Prezime, c.Email, c.BrojTelefona,
                                   p.Naziv as PaketNaziv, p.VrstaPaketa, p.Destinacija, p.Cena as PaketCena
                            FROM {_tableName} r
                            INNER JOIN Clients c ON r.ClientId = c.Id
                            INNER JOIN Packages p ON r.PackageId = p.Id
                            WHERE r.Status = {GetParameterPrefix()}status
                            ORDER BY r.DatumRezervacije DESC";

                var parameters = new Dictionary<string, object> { { "status", status } };
                var results = await ExecuteQueryAsync(sql, parameters);
                
                return results.Select(MapToReservation).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting reservations by status: {ex.Message}");
                return new List<Reservation>();
            }
        }

        /// <summary>
        /// Otkazuje rezervaciju (menja status)
        /// </summary>
        public async Task<bool> CancelReservationAsync(int reservationId)
        {
            try
            {
                var sql = $@"UPDATE {_tableName} SET Status = 'Otkazana' WHERE Id = {GetParameterPrefix()}id";
                var parameters = new Dictionary<string, object> { { "id", reservationId } };
                
                var rowsAffected = await ExecuteNonQueryAsync(sql, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cancelling reservation: {ex.Message}");
                return false;
            }
        }

        private Reservation MapToReservation(Dictionary<string, object> row)
        {
            var reservation = new Reservation
            {
                Id = Convert.ToInt32(row["Id"]),
                ClientId = Convert.ToInt32(row["ClientId"]),
                PackageId = Convert.ToInt32(row["PackageId"]),
                BrojPutnika = Convert.ToInt32(row["BrojPutnika"]),
                UkupnaCena = Convert.ToDecimal(row["UkupnaCena"]),
                Status = row["Status"].ToString() ?? "",
                Napomene = row["Napomene"]?.ToString() ?? ""
            };

            if (row["DatumRezervacije"] != null && DateTime.TryParse(row["DatumRezervacije"].ToString(), out var datumRez))
            {
                reservation.DatumRezervacije = datumRez;
            }

            if (row["DatumPutovanja"] != null && DateTime.TryParse(row["DatumPutovanja"].ToString(), out var datumPut))
            {
                reservation.DatumPutovanja = datumPut;
            }

            if (row["DatumPutovanja"] != null && DateTime.TryParse(row["DatumPutovanja"].ToString(), out var dolazak))
            {
                reservation.DatumPutovanja = dolazak;
            }

            // Dodaj informacije o klijentu i paketu za prikaz
            if (row.ContainsKey("Ime"))
            {
                reservation.ClientName = $"{row["Ime"]} {row["Prezime"]}";
                reservation.ClientEmail = row["Email"]?.ToString() ?? "";
                reservation.ClientPhone = row["BrojTelefona"]?.ToString() ?? "";
            }

            if (row.ContainsKey("PaketNaziv"))
            {
                reservation.PackageName = row["PaketNaziv"]?.ToString() ?? "";
                reservation.PackageType = row["VrstaPaketa"]?.ToString() ?? "";
                reservation.PackageDestination = row["Destinacija"]?.ToString() ?? "";
                if (row["PaketCena"] != null && decimal.TryParse(row["PaketCena"].ToString(), out var cena))
                {
                    reservation.PackagePrice = cena;
                }
            }

            return reservation;
        }
    }
}
