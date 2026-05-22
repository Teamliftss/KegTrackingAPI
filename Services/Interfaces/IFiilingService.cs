using KegTrackingAPI.DTOs;

namespace KegTrackingAPI.Services.Interfaces
{
    public interface IFiilingService
    {
        Task<string> SaveFiilingAsync(FiilingDto dto);
      
    }
}
