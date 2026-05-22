using KegTrackingAPI.DTOs;
using KegTrackingAPI.Models;

namespace KegTrackingAPI.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task RegisterAsync(RegisterDto dto, string passwordHash, CancellationToken ct = default);
        Task<User?> GetUserByUsernameAsync(int UserId, CancellationToken ct = default);
        Task<User?> GetUserByIdAsync(int userId, CancellationToken ct = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);

        // sha256Lookup = fast indexed DB lookup; tokenHash = BCrypt for actual verification
        Task SaveRefreshTokenAsync(int userId, string tokenHash, string sha256Lookup, DateTime expiresAt, CancellationToken ct = default);
        Task<RefreshToken?> GetRefreshTokenAsync(string sha256Lookup, CancellationToken ct = default);
        Task RevokeRefreshTokenAsync(int tokenId, CancellationToken ct = default);
        Task RevokeAllUserRefreshTokensAsync(int userId, CancellationToken ct = default);
    }
}
