using KegTrackingAPI.DTOs;

namespace KegTrackingAPI.Services.Interfaces
{
    public interface IKegRegistrationService
    {
        Task RegisterKegAsync(RegistrationDto dto, CancellationToken ct = default);
    }
}
