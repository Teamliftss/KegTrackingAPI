namespace KegTrackingAPI.Models
{
    /// <summary>
    /// Domain model for a user. Repository returns this instead of raw DataRow.
    /// This means the rest of the code is refactor-safe and gets IntelliSense.
    /// </summary>
    public class User
    {
        public int Id { get; init; }
        public int UserId { get; init; } 
        public string Email { get; init; } = string.Empty;
        public string FullName { get; init; } = string.Empty;
        public string Mobile { get; init; } = string.Empty;
        public string PasswordHash { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
    }

    public class RefreshToken
    {
        public int Id { get; init; }
        public int UserId { get; init; }
        public string TokenHash { get; init; } = string.Empty;
        public DateTime ExpiresAt { get; init; }
        public bool IsRevoked { get; init; }
        public DateTime CreatedAt { get; init; }

        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
        public bool IsValid => !IsRevoked && !IsExpired;
    }
}
