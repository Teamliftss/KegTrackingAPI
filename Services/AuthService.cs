using KegTrackingAPI.Common.Exceptions;
using KegTrackingAPI.DTOs;
using KegTrackingAPI.Helpers;
using KegTrackingAPI.Models;
using KegTrackingAPI.Repositories;
using KegTrackingAPI.Repositories.Interfaces;
using KegTrackingAPI.Services.Interfaces;

namespace KegTrackingAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repo;
        private readonly JwtService _jwt;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IAuthRepository repo, JwtService jwt, ILogger<AuthService> logger)
        {
            _repo = repo;
            _jwt = jwt;
            _logger = logger;
        }

        // ✅ CancellationToken propagated all the way from Controller → Service → Repository → DbHelper.
        // If the client disconnects mid-request, the entire DB call chain cancels cleanly.
        // Without this, a disconnected client's DB query would run to completion — wasting CPU + connections.

        public async Task RegisterAsync(RegisterDto dto, CancellationToken ct = default)
        {
            var existingUser = await _repo.GetUserByUsernameAsync(dto.UserId, ct);
            if (existingUser is not null)
                throw new ConflictException($"Username '{dto.UserId}' is already taken.");

            var emailTaken = await _repo.EmailExistsAsync(dto.Email, ct);
            if (emailTaken)
                throw new ConflictException($"An account with email '{dto.Email}' already exists.");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12);
            await _repo.RegisterAsync(dto, passwordHash, ct);

            _logger.LogInformation("New user registered: {Username}", dto.UserId);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
        {
            var user = await _repo.GetUserByUsernameAsync(dto.UserId, ct)
                ?? throw new UnauthorizedException("Invalid username or password.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid username or password.");

            if (!user.IsActive)
                throw new UnauthorizedException("This account has been deactivated. Please contact support.");

            return await GenerateAuthResponseAsync(user, ct);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string rawRefreshToken, CancellationToken ct = default)
        {
            // ✅ SHA256 lookup first (fast, indexed) — then BCrypt verify on the single result
            string sha256Lookup = AuthRepository.ComputeSha256Lookup(rawRefreshToken);
            var storedToken = await _repo.GetRefreshTokenAsync(sha256Lookup, ct)
                ?? throw new UnauthorizedException("Invalid or expired refresh token.");

            // BCrypt verify the one token we found
            if (!BCrypt.Net.BCrypt.Verify(rawRefreshToken, storedToken.TokenHash))
                throw new UnauthorizedException("Invalid or expired refresh token.");

            if (!storedToken.IsValid)
                throw new UnauthorizedException("Refresh token has expired or been revoked. Please log in again.");

            var user = await _repo.GetUserByIdAsync(storedToken.UserId, ct)
                ?? throw new UnauthorizedException("User account no longer exists.");

            // Rotate: revoke old, issue new
            await _repo.RevokeRefreshTokenAsync(storedToken.Id, ct);
            return await GenerateAuthResponseAsync(user, ct);
        }

        public async Task RevokeRefreshTokenAsync(string rawRefreshToken, CancellationToken ct = default)
        {
            string sha256Lookup = AuthRepository.ComputeSha256Lookup(rawRefreshToken);
            var storedToken = await _repo.GetRefreshTokenAsync(sha256Lookup, ct);
            if (storedToken is not null)
                await _repo.RevokeRefreshTokenAsync(storedToken.Id, ct);
            // Silently succeed — idempotent logout
        }

        // ─── Private Helpers ──────────────────────────────────────────────────────

        private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user, CancellationToken ct = default)
        {
            var (accessToken, expiry) = _jwt.GenerateAccessToken(user.Id, user.UserId, user.Role);

            // ✅ Two-hash strategy:
            // rawToken → SHA256 (indexed DB lookup, O(1)) + BCrypt (verification, timing-safe)
            // Client gets raw token. Neither hash can be reversed.
            string rawRefreshToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            string sha256Lookup = AuthRepository.ComputeSha256Lookup(rawRefreshToken);
            string bcryptHash = BCrypt.Net.BCrypt.HashPassword(rawRefreshToken, workFactor: 6);

            await _repo.SaveRefreshTokenAsync(user.Id, bcryptHash, sha256Lookup, DateTime.UtcNow.AddDays(7), ct);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = rawRefreshToken,
                AccessTokenExpiry = expiry,
                User = new UserProfileDto
                {
                    Id = user.Id,
                    Username = user.UserId.ToString(),
                    Email = user.Email,
                    FullName = user.FullName,
                    Role = user.Role
                }
            };
        }
    }
}
