using System.Linq.Expressions;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.DataAccess
{
    /// <summary>
    /// Repository implementacija za Package model
    /// </summary>
    public class PackageRepository : BaseRepository<Package>
    {
        public PackageRepository(IDatabaseConnection dbConnection) 
            : base(dbConnection, "Packages")
        {
        }

        public override async Task<Package?> GetByIdAsync(int id)
        {
            try
            {
                var sql = $"SELECT * FROM {_tableName} WHERE Id = {GetParameterPrefix()}id";
                var parameters = new Dictionary<string, object> { { "id", id } };
                
                var results = await ExecuteQueryAsync(sql, parameters);
                var result = results.FirstOrDefault();
                
                return result != null ? MapToPackage(result) : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting package by id: {ex.Message}");
                return null;
            }
        }

        public override async Task<IEnumerable<Package>> GetAllAsync()
        {
            try
            {
                await CreateTableIfNotExistsAsync();
                
                var sql = $"SELECT * FROM {_tableName} WHERE Aktivan = 1 ORDER BY VrstaPaketa, Naziv";
                var results = await ExecuteQueryAsync(sql);
                
                return results.Select(MapToPackage).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting all packages: {ex.Message}");
                return new List<Package>();
            }
        }

        public override async Task<IEnumerable<Package>> FindAsync(Expression<Func<Package, bool>> predicate)
        {
            // Za sada vraćamo sve pa filtriramo u memoriji
            var allPackages = await GetAllAsync();
            return allPackages.Where(predicate.Compile());
        }

        public override async Task<Package> AddAsync(Package package)
        {
            try
            {
                await CreateTableIfNotExistsAsync();
                
                var sql = BuildInsertSql(package);
                var parameters = BuildInsertParameters(package);

                await ExecuteNonQueryAsync(sql, parameters);

                // Dobij ID novog paketa
                var lastIdSql = _dbConnection.DatabaseType == DatabaseType.SQLite 
                    ? "SELECT last_insert_rowid()" 
                    : "SELECT LAST_INSERT_ID()";
                
                var idResults = await ExecuteQueryAsync(lastIdSql);
                if (idResults.Any())
                {
                    package.Id = Convert.ToInt32(idResults.First().Values.First());
                }

                return package;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding package: {ex.Message}");
                throw;
            }
        }

        public override async Task<Package> UpdateAsync(Package package)
        {
            try
            {
                var sql = BuildUpdateSql(package);
                var parameters = BuildUpdateParameters(package);

                await ExecuteNonQueryAsync(sql, parameters);
                return package;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating package: {ex.Message}");
                throw;
            }
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            try
            {
                // Soft delete - postaviti Aktivan = 0
                var sql = $"UPDATE {_tableName} SET Aktivan = 0 WHERE Id = {GetParameterPrefix()}id";
                var parameters = new Dictionary<string, object> { { "id", id } };
                
                var rowsAffected = await ExecuteNonQueryAsync(sql, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting package: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> DeleteAsync(Package package)
        {
            return await DeleteAsync(package.Id);
        }

        protected override async Task CreateTableIfNotExistsAsync()
        {
            // Tabela se kreira u DatabaseInitializer
            await Task.CompletedTask;
        }

        /// <summary>
        /// Traži pakete po nazivу, destinaciji ili vrsti paketa
        /// </summary>
        public async Task<IEnumerable<Package>> SearchAsync(string searchTerm)
        {
            try
            {
                var sql = $@"SELECT * FROM {_tableName} 
                    WHERE Aktivan = 1 AND (
                        Naziv LIKE {GetParameterPrefix()}search 
                        OR Destinacija LIKE {GetParameterPrefix()}search 
                        OR VrstaPaketa LIKE {GetParameterPrefix()}search
                        OR Opis LIKE {GetParameterPrefix()}search
                    )
                    ORDER BY VrstaPaketa, Naziv";

                var parameters = new Dictionary<string, object> 
                { 
                    { "search", $"%{searchTerm}%" } 
                };

                var results = await ExecuteQueryAsync(sql, parameters);
                return results.Select(MapToPackage).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching packages: {ex.Message}");
                return new List<Package>();
            }
        }

        /// <summary>
        /// Dobija pakete po vrsti
        /// </summary>
        public async Task<IEnumerable<Package>> GetByTypeAsync(string vrstaPaketa)
        {
            try
            {
                var sql = $"SELECT * FROM {_tableName} WHERE Aktivan = 1 AND VrstaPaketa = {GetParameterPrefix()}vrsta ORDER BY Naziv";
                var parameters = new Dictionary<string, object> { { "vrsta", vrstaPaketa } };

                var results = await ExecuteQueryAsync(sql, parameters);
                return results.Select(MapToPackage).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting packages by type: {ex.Message}");
                return new List<Package>();
            }
        }

        private Package MapToPackage(Dictionary<string, object> row)
        {
            var vrstaPaketa = row["VrstaPaketa"].ToString() ?? "";
            
            Package package = vrstaPaketa switch
            {
                "More" => new AranzmanZaMore(),
                "Planine" => new AranzmanZaPlanine(),
                "Ekskurzija" => new Ekskurzija(),
                "Krstarenje" => new Krstarenje(),
                _ => new AranzmanZaMore() // Default
            };

            // Osnovna svojstva
            package.Id = Convert.ToInt32(row["Id"]);
            package.Naziv = row["Naziv"].ToString() ?? "";
            package.Cena = Convert.ToDecimal(row["Cena"]);
            package.VrstaPaketa = vrstaPaketa;
            package.Opis = row["Opis"]?.ToString() ?? "";
            package.Destinacija = row["Destinacija"].ToString() ?? "";
            package.TipPrevoza = row["TipPrevoza"].ToString() ?? "";
            package.BrojDana = row["BrojDana"] != DBNull.Value ? Convert.ToInt32(row["BrojDana"]) : 1;
            package.Aktivan = Convert.ToBoolean(row["Aktivan"]);

            if (row["DatumKreiranja"] != null && DateTime.TryParse(row["DatumKreiranja"].ToString(), out var datum))
            {
                package.DatumKreiranja = datum;
            }

            // Specifična svojstva po tipu
            MapSpecificProperties(package, row);

            return package;
        }

        private void MapSpecificProperties(Package package, Dictionary<string, object> row)
        {
            switch (package)
            {
                case AranzmanZaMore more:
                    more.VrstaSmestaja = row["VrstaSmestaja"]?.ToString() ?? "";
                    more.ZvezdiceHotela = row["ZvezdiceHotela"] != DBNull.Value ? Convert.ToInt32(row["ZvezdiceHotela"]) : 0;
                    more.UkljucenDorucak = Convert.ToBoolean(row["UkljucenDorucak"]);
                    more.UkljucenRucak = Convert.ToBoolean(row["UkljucenRucak"]);
                    more.UkljucenVecera = Convert.ToBoolean(row["UkljucenVecera"]);
                    break;

                case AranzmanZaPlanine planine:
                    planine.VrstaSmestaja = row["VrstaSmestaja"]?.ToString() ?? "";
                    planine.DodatneAktivnosti = row["DodatneAktivnosti"]?.ToString() ?? "";
                    planine.VodicUsluge = Convert.ToBoolean(row["VodicUsluge"]);
                    planine.SkijaskaOprema = Convert.ToBoolean(row["SkijaskaOprema"]);
                    break;

                case Ekskurzija ekskurzija:
                    ekskurzija.Vodic = row["Vodic"]?.ToString() ?? "";
                    ekskurzija.Trajanje = row["Trajanje"] != DBNull.Value ? Convert.ToInt32(row["Trajanje"]) : 0;
                    ekskurzija.ObilasciMesta = row["ObilasciMesta"]?.ToString() ?? "";
                    ekskurzija.UkljucenUlaznice = Convert.ToBoolean(row["UkljucenUlaznice"]);
                    break;

                case Krstarenje krstarenje:
                    krstarenje.Brod = row["Brod"]?.ToString() ?? "";
                    krstarenje.Ruta = row["Ruta"]?.ToString() ?? "";
                    if (row["DatumPolaska"] != null && DateTime.TryParse(row["DatumPolaska"].ToString(), out var datumPolaska))
                    {
                        krstarenje.DatumPolaska = datumPolaska;
                    }
                    krstarenje.TipKabine = row["TipKabine"]?.ToString() ?? "";
                    krstarenje.AllInclusive = Convert.ToBoolean(row["AllInclusive"]);
                    break;
            }
        }

        private string BuildInsertSql(Package package)
        {
            return $@"INSERT INTO {_tableName} 
                (Naziv, Cena, VrstaPaketa, Opis, Destinacija, TipPrevoza, BrojDana, 
                 VrstaSmestaja, ZvezdiceHotela, UkljucenDorucak, UkljucenRucak, UkljucenVecera,
                 DodatneAktivnosti, VodicUsluge, SkijaskaOprema,
                 Vodic, Trajanje, ObilasciMesta, UkljucenUlaznice,
                 Brod, Ruta, DatumPolaska, TipKabine, AllInclusive, Aktivan) 
                VALUES ({GetParameterPrefix()}naziv, {GetParameterPrefix()}cena, {GetParameterPrefix()}vrsta, 
                        {GetParameterPrefix()}opis, {GetParameterPrefix()}destinacija, {GetParameterPrefix()}prevoz, 
                        {GetParameterPrefix()}dani, {GetParameterPrefix()}smestaj, {GetParameterPrefix()}zvezdice, 
                        {GetParameterPrefix()}dorucak, {GetParameterPrefix()}rucak, {GetParameterPrefix()}vecera,
                        {GetParameterPrefix()}aktivnosti, {GetParameterPrefix()}vodicusluge, {GetParameterPrefix()}skije,
                        {GetParameterPrefix()}vodic, {GetParameterPrefix()}trajanje, {GetParameterPrefix()}obilasci, 
                        {GetParameterPrefix()}ulaznice, {GetParameterPrefix()}brod, {GetParameterPrefix()}ruta, 
                        {GetParameterPrefix()}polazak, {GetParameterPrefix()}kabina, {GetParameterPrefix()}allinclusive,
                        {GetParameterPrefix()}aktivan)";
        }

        private string BuildUpdateSql(Package package)
        {
            return $@"UPDATE {_tableName} SET 
                Naziv = {GetParameterPrefix()}naziv, Cena = {GetParameterPrefix()}cena, 
                VrstaPaketa = {GetParameterPrefix()}vrsta, Opis = {GetParameterPrefix()}opis, 
                Destinacija = {GetParameterPrefix()}destinacija, TipPrevoza = {GetParameterPrefix()}prevoz, 
                BrojDana = {GetParameterPrefix()}dani, VrstaSmestaja = {GetParameterPrefix()}smestaj, 
                ZvezdiceHotela = {GetParameterPrefix()}zvezdice, UkljucenDorucak = {GetParameterPrefix()}dorucak, 
                UkljucenRucak = {GetParameterPrefix()}rucak, UkljucenVecera = {GetParameterPrefix()}vecera,
                DodatneAktivnosti = {GetParameterPrefix()}aktivnosti, VodicUsluge = {GetParameterPrefix()}vodicusluge, 
                SkijaskaOprema = {GetParameterPrefix()}skije, Vodic = {GetParameterPrefix()}vodic, 
                Trajanje = {GetParameterPrefix()}trajanje, ObilasciMesta = {GetParameterPrefix()}obilasci, 
                UkljucenUlaznice = {GetParameterPrefix()}ulaznice, Brod = {GetParameterPrefix()}brod, 
                Ruta = {GetParameterPrefix()}ruta, DatumPolaska = {GetParameterPrefix()}polazak, 
                TipKabine = {GetParameterPrefix()}kabina, AllInclusive = {GetParameterPrefix()}allinclusive
                WHERE Id = {GetParameterPrefix()}id";
        }

        private Dictionary<string, object> BuildInsertParameters(Package package)
        {
            return BuildParametersCommon(package, false);
        }

        private Dictionary<string, object> BuildUpdateParameters(Package package)
        {
            var parameters = BuildParametersCommon(package, true);
            parameters["id"] = package.Id;
            return parameters;
        }

        private Dictionary<string, object> BuildParametersCommon(Package package, bool isUpdate)
        {
            var parameters = new Dictionary<string, object>
            {
                { "naziv", package.Naziv },
                { "cena", package.Cena },
                { "vrsta", package.VrstaPaketa },
                { "opis", package.Opis },
                { "destinacija", package.Destinacija },
                { "prevoz", package.TipPrevoza },
                { "dani", package.BrojDana },
                { "aktivan", package.Aktivan ? 1 : 0 }
            };

            // Dodaj specifične parametre na osnovu tipa
            AddSpecificParameters(parameters, package);

            return parameters;
        }

        private void AddSpecificParameters(Dictionary<string, object> parameters, Package package)
        {
            // Inicijalizuj sve parametre na null
            parameters["smestaj"] = DBNull.Value;
            parameters["zvezdice"] = DBNull.Value;
            parameters["dorucak"] = 0;
            parameters["rucak"] = 0;
            parameters["vecera"] = 0;
            parameters["aktivnosti"] = DBNull.Value;
            parameters["vodicusluge"] = 0;
            parameters["skije"] = 0;
            parameters["vodic"] = DBNull.Value;
            parameters["trajanje"] = DBNull.Value;
            parameters["obilasci"] = DBNull.Value;
            parameters["ulaznice"] = 0;
            parameters["brod"] = DBNull.Value;
            parameters["ruta"] = DBNull.Value;
            parameters["polazak"] = DBNull.Value;
            parameters["kabina"] = DBNull.Value;
            parameters["allinclusive"] = 0;

            // Postavi specifične vrednosti
            switch (package)
            {
                case AranzmanZaMore more:
                    parameters["smestaj"] = more.VrstaSmestaja;
                    parameters["zvezdice"] = more.ZvezdiceHotela;
                    parameters["dorucak"] = more.UkljucenDorucak ? 1 : 0;
                    parameters["rucak"] = more.UkljucenRucak ? 1 : 0;
                    parameters["vecera"] = more.UkljucenVecera ? 1 : 0;
                    break;

                case AranzmanZaPlanine planine:
                    parameters["smestaj"] = planine.VrstaSmestaja;
                    parameters["aktivnosti"] = planine.DodatneAktivnosti;
                    parameters["vodicusluge"] = planine.VodicUsluge ? 1 : 0;
                    parameters["skije"] = planine.SkijaskaOprema ? 1 : 0;
                    break;

                case Ekskurzija ekskurzija:
                    parameters["vodic"] = ekskurzija.Vodic;
                    parameters["trajanje"] = ekskurzija.Trajanje;
                    parameters["obilasci"] = ekskurzija.ObilasciMesta;
                    parameters["ulaznice"] = ekskurzija.UkljucenUlaznice ? 1 : 0;
                    break;

                case Krstarenje krstarenje:
                    parameters["brod"] = krstarenje.Brod;
                    parameters["ruta"] = krstarenje.Ruta;
                    parameters["polazak"] = krstarenje.DatumPolaska.ToString("yyyy-MM-dd");
                    parameters["kabina"] = krstarenje.TipKabine;
                    parameters["allinclusive"] = krstarenje.AllInclusive ? 1 : 0;
                    break;
            }
        }
    }
}
