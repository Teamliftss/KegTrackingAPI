using KegTrackingAPI.DTOs;

namespace KegTrackingAPI.Repositories.Interfaces
{
    public interface IKegRegistration
    {
        Task RegisterKegAsync(RegistrationDto dto,CancellationToken ct = default);
    }
}
