using KegTrackingAPI.DTOs;
using KegTrackingAPI.Repositories;
using KegTrackingAPI.Repositories.Interfaces;
using KegTrackingAPI.Services.Interfaces;

namespace KegTrackingAPI.Services
{
    public class KegRegistrationServicecs : IKegRegistrationService
    {
        private readonly IKegRegistration  _repo; 
        private readonly ILogger<KegRegistrationServicecs> _logger;
        public KegRegistrationServicecs(IKegRegistration repo, ILogger<KegRegistrationServicecs> logger )
        {
            _repo = repo;
            _logger = logger;
            
        }
        public async Task RegisterKegAsync(RegistrationDto dto, CancellationToken ct = default)
        {
            if (dto.Quantity <= 0)
                throw new Exception("Quantity must be greater than zero."); 
            await _repo.RegisterKegAsync(dto, ct);
            _logger.LogInformation("Keg Registered Successfully. Capacity: {Capacity}, Quantity: {Quantity}", dto.Keg_Type_Id, dto.Quantity);
        }
    }
    }

