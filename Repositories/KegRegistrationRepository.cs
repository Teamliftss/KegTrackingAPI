using KegTrackingAPI.DTOs;
using KegTrackingAPI.Helpers;
using KegTrackingAPI.Helpers.Interfaces;
using KegTrackingAPI.Repositories.Interfaces;
using MySqlConnector;

namespace KegTrackingAPI.Repositories
{
    public class KegRegistrationRepository : IKegRegistration
    {
        private readonly IDbHelper _db;
        public KegRegistrationRepository(IDbHelper db )
        {
            _db = db;
            
        }


        public async Task RegisterKegAsync(RegistrationDto dto, CancellationToken ct = default)
        {
            try
            {
                var parameters = new List<MySqlParameter>
            { new MySqlParameter("p_capacity_litres", dto.Keg_Type_Id),
                new MySqlParameter("p_quantity", dto.Quantity),
                new MySqlParameter("p_registered_by", dto.Registered_by) };
                await _db.ExecuteNonQueryAsync("sp_keg_registration", parameters, ct);
            }
            catch(Exception ex)
            {
              string msg=  ex.Message;

            }
            
        }
    }
}
