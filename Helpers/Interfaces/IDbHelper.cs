using MySqlConnector;
using System.Data;

namespace KegTrackingAPI.Helpers.Interfaces
{
    public interface IDbHelper
    {
        Task<DataTable> ExecuteReaderAsync(string spName, List<MySqlParameter> parameters, CancellationToken cancellationToken = default);
        Task<int> ExecuteNonQueryAsync(string spName, List<MySqlParameter> parameters, CancellationToken cancellationToken = default);
        Task<object?> ExecuteScalarAsync(string spName, List<MySqlParameter> parameters, CancellationToken cancellationToken = default);
    }
}
