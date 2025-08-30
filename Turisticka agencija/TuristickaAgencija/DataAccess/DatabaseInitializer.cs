using TuristickaAgencija.Patterns;

namespace TuristickaAgencija.DataAccess
{
    /// <summary>
    /// Klasa za inicijalizaciju baze podataka - kreira sve tabele i ubacuje test podatke
    /// </summary>
    public static class DatabaseInitializer
    {
        /// <summary>
        /// Kreira sve potrebne tabele u bazi podataka
        /// </summary>
        public static async Task InitializeDatabaseAsync()
        {
            try
            {
                var config = ConfigurationManager.Instance;
                var dbConnection = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);

                // Test konekcije
                if (!await dbConnection.TestConnectionAsync())
                {
                    throw new Exception("Ne mogu da se povezem sa bazom podataka.");
                }

                await dbConnection.CreateDatabaseIfNotExistsAsync();

                // Kreiraj tabele
                await CreateAllTablesAsync(dbConnection);

                // Ubaci test podatke ako baza je prazna
                await SeedTestDataAsync(dbConnection);

                Console.WriteLine("Baza podataka je uspešno inicijalizovana.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Greška pri inicijalizaciji baze: {ex.Message}");
                throw;
            }
        }

        private static async Task CreateAllTablesAsync(IDatabaseConnection dbConnection)
        {
            var createTablesScript = dbConnection.DatabaseType == DatabaseType.SQLite
                ? GetSQLiteSchema()
                : GetMySQLSchema();

            await dbConnection.ExecuteSchemaScriptAsync(createTablesScript);
        }

        private static string GetSQLiteSchema()
        {
            return @"
-- Kreiranje tabele za klijente
CREATE TABLE IF NOT EXISTS Clients (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Ime TEXT NOT NULL,
    Prezime TEXT NOT NULL,
    BrojPasosa TEXT NOT NULL UNIQUE,
    DatumRodjenja TEXT NOT NULL,
    Email TEXT NOT NULL,
    BrojTelefona TEXT NOT NULL,
    DatumRegistracije TEXT DEFAULT CURRENT_TIMESTAMP
);

-- Kreiranje tabele za destinacije
CREATE TABLE IF NOT EXISTS Destinations (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Naziv TEXT NOT NULL,
    Zemlja TEXT NOT NULL,
    Region TEXT,
    Opis TEXT,
    Tip TEXT,
    Popularna INTEGER DEFAULT 0,
    ProsecnaCena REAL,
    Valuta TEXT DEFAULT 'RSD',
    DatumDodavanja TEXT DEFAULT CURRENT_TIMESTAMP,
    Aktivna INTEGER DEFAULT 1
);

-- Kreiranje tabele za pakete
CREATE TABLE IF NOT EXISTS Packages (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Naziv TEXT NOT NULL,
    Cena REAL NOT NULL,
    VrstaPaketa TEXT NOT NULL,
    Opis TEXT,
    Destinacija TEXT NOT NULL,
    TipPrevoza TEXT NOT NULL,
    BrojDana INTEGER DEFAULT 1,
    DatumKreiranja TEXT DEFAULT CURRENT_TIMESTAMP,
    Aktivan INTEGER DEFAULT 1,
    
    -- Specifična polja za AranzmanZaMore
    VrstaSmestaja TEXT,
    ZvezdiceHotela INTEGER,
    UkljucenDorucak INTEGER DEFAULT 0,
    UkljucenRucak INTEGER DEFAULT 0,
    UkljucenVecera INTEGER DEFAULT 0,
    
    -- Specifična polja za AranzmanZaPlanine
    DodatneAktivnosti TEXT,
    VodicUsluge INTEGER DEFAULT 0,
    SkijaskaOprema INTEGER DEFAULT 0,
    
    -- Specifična polja za Ekskurziju
    Vodic TEXT,
    Trajanje INTEGER,
    ObilasciMesta TEXT,
    UkljucenUlaznice INTEGER DEFAULT 0,
    
    -- Specifična polja za Krstarenje
    Brod TEXT,
    Ruta TEXT,
    DatumPolaska TEXT,
    TipKabine TEXT,
    AllInclusive INTEGER DEFAULT 0
);

-- Kreiranje tabele za rezervacije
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

-- Kreiranje indeksa za bolje performanse
CREATE INDEX IF NOT EXISTS idx_clients_passport ON Clients(BrojPasosa);
CREATE INDEX IF NOT EXISTS idx_clients_email ON Clients(Email);
CREATE INDEX IF NOT EXISTS idx_reservations_client ON Reservations(ClientId);
CREATE INDEX IF NOT EXISTS idx_reservations_package ON Reservations(PackageId);
CREATE INDEX IF NOT EXISTS idx_reservations_status ON Reservations(Status);
CREATE INDEX IF NOT EXISTS idx_packages_type ON Packages(VrstaPaketa);
CREATE INDEX IF NOT EXISTS idx_packages_destination ON Packages(Destinacija);
";
        }

        private static string GetMySQLSchema()
        {
            return @"
-- MySQL schema će biti implementiran kasnije
CREATE TABLE IF NOT EXISTS Clients (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Ime VARCHAR(50) NOT NULL,
    Prezime VARCHAR(50) NOT NULL,
    BrojPasosa VARCHAR(20) NOT NULL UNIQUE,
    DatumRodjenja DATE NOT NULL,
    Email VARCHAR(100) NOT NULL,
    BrojTelefona VARCHAR(20) NOT NULL,
    DatumRegistracije TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
";
        }

        private static async Task SeedTestDataAsync(IDatabaseConnection dbConnection)
        {
            try
            {
                // Proveri da li već ima podataka
                var checkDataScript = "SELECT COUNT(*) FROM Clients";
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Napomena: Test podaci možda već postoje - {ex.Message}");
            }
        }
    }
}
