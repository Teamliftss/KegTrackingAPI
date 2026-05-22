using KegTrackingAPI.DTOs;

namespace KegTrackingAPI.Repositories.Interfaces
{
    public interface IFiilingRepository
    {
        Task<string> SaveFiilingAsync(FiilingDto dto);
        
    }
}