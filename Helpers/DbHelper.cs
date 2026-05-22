using KegTrackingAPI.Helpers.Interfaces;
using MySqlConnector;
using System.Data;

namespace KegTrackingAPI.Helpers
{
    public class DbHelper : IDbHelper
    {
        private readonly IConfiguration _config;
        private readonly ILogger<DbHelper> _logger;

        // ✅ LEAK FIX: CommandTimeout prevents connections hanging forever
        // If DB is slow/dead, request fails in 30s instead of leaking the thread forever
        private const int CommandTimeoutSeconds = 30;

        public DbHelper(IConfiguration config, ILogger<DbHelper> logger)
        {
            _config = config;
            _logger = logger;
        }

        private MySqlConnection GetConnection()
        {
            var connectionString = _config.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Database connection string 'Default' is not configured.");
            return new MySqlConnection(connectionString);
        }

        public async Task<DataTable> ExecuteReaderAsync(
            string spName,
            List<MySqlParameter> parameters,
            CancellationToken cancellationToken = default)
        {
            // ✅ LEAK FIX: 'await using' guarantees Dispose() even if exception is thrown mid-read.
            // Without this, if dt.Load(reader) throws, the connection stays open until GC.
            await using var con = GetConnection();
            await using var cmd = BuildCommand(spName, con, parameters);

            await con.OpenAsync(cancellationToken);

            // ✅ LEAK FIX: CommandBehavior.CloseConnection ensures the underlying
            // connection is closed the moment the reader is disposed — critical safety net.
            await using var reader = await cmd.ExecuteReaderAsync(
                CommandBehavior.CloseConnection, cancellationToken);

            // ✅ LEAK FIX: DataTable implements IDisposable.
            // We fill it here then return, so we own its lifetime — caller gets data, not the object.
            // For large result sets this is unavoidable (we need it in memory),
            // but we explicitly clear it after mapping in the repository.
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        public async Task<int> ExecuteNonQueryAsync(
            string spName,
            List<MySqlParameter> parameters,
            CancellationToken cancellationToken = default)
        {
            await using var con = GetConnection();
            await using var cmd = BuildCommand(spName, con, parameters);

            await con.OpenAsync(cancellationToken);
            return await cmd.ExecuteNonQueryAsync(cancellationToken);
        }

        public async Task<object?> ExecuteScalarAsync(
            string spName,
            List<MySqlParameter> parameters,
            CancellationToken cancellationToken = default)
        {
            await using var con = GetConnection();
            await using var cmd = BuildCommand(spName, con, parameters);

            await con.OpenAsync(cancellationToken);
            return await cmd.ExecuteScalarAsync(cancellationToken);
        }

        // ─── Private Helpers ──────────────────────────────────────────────────────

        private static MySqlCommand BuildCommand(string spName, MySqlConnection con, List<MySqlParameter> parameters)
        {
            var cmd = new MySqlCommand(spName, con)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = CommandTimeoutSeconds   // ✅ LEAK FIX: prevents zombie connections
            };
            cmd.Parameters.AddRange(parameters.ToArray());
            return cmd;
        }
    }
}
