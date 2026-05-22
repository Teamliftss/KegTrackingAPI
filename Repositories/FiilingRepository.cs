


using KegTrackingAPI.DTOs;
using KegTrackingAPI.Repositories.Interfaces;
using MySqlConnector;
using System.Data;

namespace KegTrackingAPI.Repositories
{
    public class FiilingRepository : IFiilingRepository
    {
        private readonly IConfiguration _configuration;

        public FiilingRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> SaveFiilingAsync(FiilingDto dto)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("Default");

                using MySqlConnection conn = new MySqlConnection(connectionString);

                await conn.OpenAsync();

                using MySqlCommand cmd = new MySqlCommand("sp_SaveFiiling", conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("p_batch_no", dto.BatchNo);

                cmd.Parameters.AddWithValue("p_keg_type_id", dto.KegTypeId);
                cmd.Parameters.AddWithValue("p_quantity", dto.Quantity);
                cmd.Parameters.AddWithValue("p_product", dto.Product);
                cmd.Parameters.AddWithValue("p_fill_level_pct", dto.FillLevelPct);
                cmd.Parameters.AddWithValue("p_filled_by", dto.FilledBy);

                await cmd.ExecuteNonQueryAsync();

                return "Fiiling saved successfully";
            }
            catch (MySqlException ex)
            {
                return ex.Message;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}


