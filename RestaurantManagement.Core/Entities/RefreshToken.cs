
namespace RestaurantManagement.Core.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }

        // Store the SHA256 hash, never the raw token
        public string TokenHash { get; set; } = string.Empty;

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public bool IsRevoked => RevokedAt.HasValue;

        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    }
}
