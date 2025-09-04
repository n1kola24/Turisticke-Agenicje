using System.Data;
using Dapper;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.DataAccess
{
    /// <summary>
    /// Repository klasa za destinacije
    /// </summary>
    public class DestinationRepository
    {
        private readonly IDbConnection _connection;

        public DestinationRepository(IDbConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        /// <summary>
        /// Dodaje novu destinaciju u bazu i vra?a je sa ID-jem
        /// </summary>
        public async Task<Destination> AddAsync(Destination destination)
        {
            if (destination == null) throw new ArgumentNullException(nameof(destination));

            string sql;

            // Provera tipa konekcije
            if (_connection is Microsoft.Data.Sqlite.SqliteConnection)
            {
                // ? SQLite koristi last_insert_rowid()
                sql = @"INSERT INTO Destinations 
                (Naziv, Zemlja, Region, Opis, Popularna)
                VALUES (@Naziv, @Zemlja, @Region, @Opis, @Popularna);
                SELECT last_insert_rowid();";
            }
            else
            {
                // ? SQL Server ili MySQL
                sql = @"INSERT INTO Destinations 
                (Naziv, Zemlja, Region, Opis, Popularna)
                VALUES (@Naziv, @Zemlja, @Region, @Opis, @Popularna);
                SELECT CAST(SCOPE_IDENTITY() as int);";
            }

            var id = await _connection.ExecuteScalarAsync<int>(sql, destination);
            destination.Id = id;
            return destination;
        }

        /// <summary>
        /// Vra?a sve destinacije iz baze
        /// </summary>
        public async Task<IEnumerable<Destination>> GetAllAsync()
        {
            var sql = "SELECT * FROM Destinations";
            return await _connection.QueryAsync<Destination>(sql);
        }

        /// <summary>
        /// Vra?a destinaciju po ID-ju
        /// </summary>
        public async Task<Destination?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM Destinations WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<Destination>(sql, new { Id = id });
        }

        /// <summary>
        /// Pretraga destinacija po nazivu, zemlji ili regionu
        /// </summary>
        public async Task<IEnumerable<Destination>> SearchAsync(string query)
        {
            var sql = @"SELECT * FROM Destinations 
                        WHERE Naziv LIKE @Query 
                           OR Zemlja LIKE @Query 
                           OR Region LIKE @Query";
            return await _connection.QueryAsync<Destination>(sql, new { Query = $"%{query}%" });
        }

        /// <summary>
        /// Ažurira postoje?u destinaciju
        /// </summary>
        public async Task<bool> UpdateAsync(Destination destination)
        {
            var sql = @"UPDATE Destinations 
                        SET Naziv=@Naziv, Zemlja=@Zemlja, Region=@Region, 
                            Opis=@Opis, Popularna=@Popularna
                        WHERE Id=@Id";

            var rows = await _connection.ExecuteAsync(sql, destination);
            return rows > 0;
        }

        /// <summary>
        /// Briše destinaciju iz baze (hard delete)
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var sql = "DELETE FROM Destinations WHERE Id = @Id";
            var rows = await _connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }
    }
}
