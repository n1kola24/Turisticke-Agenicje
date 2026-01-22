using System.Data;
using System.Linq.Expressions;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.DataAccess
{
    public class DestinationRepository : BaseRepository<Destination>
    {
        public DestinationRepository(IDatabaseConnection dbConnection) 
            : base(dbConnection, "Destinations")
        {
        }

        public override async Task<Destination> AddAsync(Destination destination)
        {
            if (destination == null) throw new ArgumentNullException(nameof(destination));

            try
            {
                await CreateTableIfNotExistsAsync();
                
                var sql = $@"INSERT INTO {_tableName} 
                    (Naziv, Zemlja, Region, Opis, Popularna) 
                    VALUES ({GetParameterPrefix()}naziv, {GetParameterPrefix()}zemlja, {GetParameterPrefix()}region, 
                           {GetParameterPrefix()}opis, {GetParameterPrefix()}popularna)";

                var parameters = new Dictionary<string, object>
                {
                    { "naziv", destination.Naziv },
                    { "zemlja", destination.Zemlja },
                    { "region", destination.Region ?? "" },
                    { "opis", destination.Opis ?? "" },
                    { "popularna", destination.Popularna }
                };

                await ExecuteNonQueryAsync(sql, parameters);

                // Dobij ID nove destinacije
                var lastIdSql = _dbConnection.DatabaseType == DatabaseType.SQLite 
                    ? "SELECT last_insert_rowid()" 
                    : "SELECT LAST_INSERT_ID()";
                
                var idResults = await ExecuteQueryAsync(lastIdSql);
                if (idResults.Any())
                {
                    destination.Id = Convert.ToInt32(idResults.First().Values.First());
                }

                return destination;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding destination: {ex.Message}");
                throw;
            }
        }

        public override async Task<IEnumerable<Destination>> GetAllAsync()
        {
            try
            {
                await CreateTableIfNotExistsAsync();
                
                var sql = $"SELECT * FROM {_tableName} ORDER BY Naziv";
                var results = await ExecuteQueryAsync(sql);
                
                return results.Select(MapToDestination).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting all destinations: {ex.Message}");
                return new List<Destination>();
            }
        }

        public override async Task<Destination?> GetByIdAsync(int id)
        {
            try
            {
                var sql = $"SELECT * FROM {_tableName} WHERE Id = {GetParameterPrefix()}id";
                var parameters = new Dictionary<string, object> { { "id", id } };
                
                var results = await ExecuteQueryAsync(sql, parameters);
                var result = results.FirstOrDefault();
                
                return result != null ? MapToDestination(result) : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting destination by id: {ex.Message}");
                return null;
            }
        }

        public override async Task<IEnumerable<Destination>> FindAsync(Expression<Func<Destination, bool>> predicate)
        {
            // Za sada vraćamo sve pa filtriramo u memoriji
            var allDestinations = await GetAllAsync();
            return allDestinations.Where(predicate.Compile());
        }

        public async Task<IEnumerable<Destination>> SearchAsync(string query)
        {
            try
            {
                var sql = $@"SELECT * FROM {_tableName} 
                    WHERE Naziv LIKE {GetParameterPrefix()}query 
                       OR Zemlja LIKE {GetParameterPrefix()}query 
                       OR Region LIKE {GetParameterPrefix()}query
                    ORDER BY Naziv";

                var parameters = new Dictionary<string, object> 
                { 
                    { "query", $"%{query}%" } 
                };

                var results = await ExecuteQueryAsync(sql, parameters);
                return results.Select(MapToDestination).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching destinations: {ex.Message}");
                return new List<Destination>();
            }
        }

        public override async Task<Destination> UpdateAsync(Destination destination)
        {
            try
            {
                var sql = $@"UPDATE {_tableName} 
                    SET Naziv = {GetParameterPrefix()}naziv, 
                        Zemlja = {GetParameterPrefix()}zemlja, 
                        Region = {GetParameterPrefix()}region,
                        Opis = {GetParameterPrefix()}opis, 
                        Popularna = {GetParameterPrefix()}popularna
                    WHERE Id = {GetParameterPrefix()}id";

                var parameters = new Dictionary<string, object>
                {
                    { "id", destination.Id },
                    { "naziv", destination.Naziv },
                    { "zemlja", destination.Zemlja },
                    { "region", destination.Region ?? "" },
                    { "opis", destination.Opis ?? "" },
                    { "popularna", destination.Popularna }
                };

                await ExecuteNonQueryAsync(sql, parameters);
                return destination;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating destination: {ex.Message}");
                throw;
            }
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var sql = $"DELETE FROM {_tableName} WHERE Id = {GetParameterPrefix()}id";
                var parameters = new Dictionary<string, object> { { "id", id } };
                
                var rows = await ExecuteNonQueryAsync(sql, parameters);
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting destination: {ex.Message}");
                return false;
            }
        }

        public override async Task<bool> DeleteAsync(Destination destination)
        {
            return await DeleteAsync(destination.Id);
        }

        protected override async Task CreateTableIfNotExistsAsync()
        {
            try
            {
                var sql = _dbConnection.DatabaseType == DatabaseType.SQLite
                    ? @"CREATE TABLE IF NOT EXISTS Destinations (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Naziv TEXT NOT NULL,
                        Zemlja TEXT NOT NULL,
                        Region TEXT,
                        Opis TEXT,
                        Popularna INTEGER DEFAULT 0
                      )"
                    : @"CREATE TABLE IF NOT EXISTS Destinations (
                        Id INT AUTO_INCREMENT PRIMARY KEY,
                        Naziv VARCHAR(100) NOT NULL,
                        Zemlja VARCHAR(100) NOT NULL,
                        Region VARCHAR(100),
                        Opis TEXT,
                        Popularna BOOLEAN DEFAULT FALSE
                      )";

                await ExecuteNonQueryAsync(sql);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating Destinations table: {ex.Message}");
            }
        }

        private Destination MapToDestination(Dictionary<string, object> row)
        {
            var destination = new Destination
            {
                Id = Convert.ToInt32(row["Id"]),
                Naziv = row["Naziv"].ToString() ?? "",
                Zemlja = row["Zemlja"].ToString() ?? "",
                Region = row["Region"].ToString() ?? "",
                Opis = row["Opis"].ToString() ?? ""
            };

            // Parse Popularna
            if (row["Popularna"] != null)
            {
                if (bool.TryParse(row["Popularna"].ToString(), out var popularna))
                {
                    destination.Popularna = popularna;
                }
                else if (int.TryParse(row["Popularna"].ToString(), out var popularnaInt))
                {
                    destination.Popularna = popularnaInt != 0;
                }
            }

            return destination;
        }
    }
}
