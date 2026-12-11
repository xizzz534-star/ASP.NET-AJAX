using System.ComponentModel.DataAnnotations.Schema;

namespace SecureTodo.Models;

public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByToken { get; set; }

    [NotMapped]
    public bool IsActive => RevokedAt == null && ExpiresAt > DateTime.UtcNow;
}
