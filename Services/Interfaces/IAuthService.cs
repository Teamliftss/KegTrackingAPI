using KegTrackingAPI.DTOs;

namespace KegTrackingAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto, CancellationToken ct = default);
        Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
        Task<AuthResponseDto> RefreshTokenAsync(string rawRefreshToken, CancellationToken ct = default);
        Task RevokeRefreshTokenAsync(string rawRefreshToken, CancellationToken ct = default);
    }
}
