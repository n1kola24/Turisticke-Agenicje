using System.Data;

namespace TuristickaAgencija.DataAccess
{
    public interface IDatabaseConnection : IDisposable
    {
        string ConnectionString { get; }
        DatabaseType DatabaseType { get; }
        bool IsConnected { get; }

        Task<IDbConnection> GetConnectionAsync();
        Task<bool> TestConnectionAsync();
        Task<bool> CreateDatabaseIfNotExistsAsync();
        Task<bool> ExecuteSchemaScriptAsync(string script);
    }

    public enum DatabaseType
    {
        SQLite,
        MySQL,
        SqlServer
    }
}
