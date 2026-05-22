

using KegTrackingAPI.DTOs;
using KegTrackingAPI.Repositories.Interfaces;
using KegTrackingAPI.Services.Interfaces;

namespace KegTrackingAPI.Services
{
    public class FiilingService : IFiilingService
    {
        private readonly IFiilingRepository _repository;

        public FiilingService(IFiilingRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> SaveFiilingAsync(FiilingDto dto)
        {
            return await _repository.SaveFiilingAsync(dto);
        }
    }
}