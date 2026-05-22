using KegTrackingAPI.DTOs;
using KegTrackingAPI.Helpers.Interfaces;
using KegTrackingAPI.Models;
using KegTrackingAPI.Repositories.Interfaces;
using MySqlConnector;
using System.Security.Cryptography;
using System.Text;

namespace KegTrackingAPI.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IDbHelper _db;

        public AuthRepository(IDbHelper db)
        {
            _db = db;
        }

        public async Task RegisterAsync(RegisterDto dto, string passwordHash, CancellationToken ct = default)
        {
            var parameters = new List<MySqlParameter>
            {
                new("p_full_name",     dto.FullName),
                new("p_mobile",        dto.Mobile),
                new("p_email",         dto.Email),
                new("p_role",          dto.Role),
                new("p_userid",      dto.UserId),
                new("p_password_hash", passwordHash)
            };
            await _db.ExecuteNonQueryAsync("sp_RegisterUser", parameters, ct);
        }

        public async Task<User?> GetUserByUsernameAsync(int UserId, CancellationToken ct = default)
        {
            var parameters = new List<MySqlParameter>
            {
                new("p_userid", UserId)
            };
            using var dt = await _db.ExecuteReaderAsync("sp_LoginUser", parameters, ct);
            if (dt.Rows.Count == 0) return null;
            return MapRowToUser(dt.Rows[0]);
        }

        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken ct = default)
        {
            var parameters = new List<MySqlParameter>
            {
                new("p_user_id", userId)
            };
            using var dt = await _db.ExecuteReaderAsync("sp_GetUserById", parameters, ct);
            if (dt.Rows.Count == 0) return null;
            return MapRowToUser(dt.Rows[0]);
        }

        public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            var parameters = new List<MySqlParameter>
            {
                new("p_email", email)
            };
            var result = await _db.ExecuteScalarAsync("sp_EmailExists", parameters, ct);
            return Convert.ToInt32(result) > 0;
        }

        public async Task SaveRefreshTokenAsync(int userId, string tokenHash, string sha256Lookup, DateTime expiresAt, CancellationToken ct = default)
        {
            // sp_SaveRefreshToken uses: p_userId, p_token, p_expiry  (matching your existing SP exactly)
            var parameters = new List<MySqlParameter>
            {
                new("p_userId", userId),
                new("p_token",  sha256Lookup),
                new("p_expiry", expiresAt)
            };
            await _db.ExecuteNonQueryAsync("sp_SaveRefreshToken", parameters, ct);
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string sha256Lookup, CancellationToken ct = default)
        {
            var parameters = new List<MySqlParameter>
            {
                new("p_token", sha256Lookup)
            };
            using var dt = await _db.ExecuteReaderAsync("sp_GetRefreshToken", parameters, ct);
            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new RefreshToken
            {
                Id = Convert.ToInt32(row["Id"]),
                UserId = Convert.ToInt32(row["UserId"]),
                TokenHash = row["Token"].ToString()!,
                ExpiresAt = Convert.ToDateTime(row["ExpiryDate"]),
                IsRevoked = Convert.ToBoolean(row["IsRevoked"]),
                CreatedAt = DateTime.UtcNow
            };
        }

        public async Task RevokeRefreshTokenAsync(int tokenId, CancellationToken ct = default)
        {
            var parameters = new List<MySqlParameter>
            {
                new("p_token_id", tokenId)
            };
            await _db.ExecuteNonQueryAsync("sp_RevokeRefreshToken", parameters, ct);
        }

        public async Task RevokeAllUserRefreshTokensAsync(int userId, CancellationToken ct = default)
        {
            var parameters = new List<MySqlParameter>
            {
                new("p_user_id", userId)
            };
            await _db.ExecuteNonQueryAsync("sp_RevokeAllUserTokens", parameters, ct);
        }

        public static string ComputeSha256Lookup(string rawToken)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        // Column names match sp_LoginUser exactly: id, full_name, mobile, email, role, USER_NAME, password_hash
        private static User MapRowToUser(System.Data.DataRow row) => new()
        {
            Id = Convert.ToInt32(row["id"]),
            UserId = Convert.ToInt32(row["id"]),
            Email = row["email"].ToString()!,
            FullName = row["full_name"].ToString()!,
            Mobile = row["mobile"].ToString()!,
            PasswordHash = row["password_hash"].ToString()!,
            Role = row["role"].ToString()!,
            // sp_LoginUser already filters WHERE status = 'Active' — so IsActive is always true here
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }
}
