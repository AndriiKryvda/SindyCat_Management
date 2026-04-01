using System.ComponentModel.DataAnnotations;

namespace PrintTracker.Api.Models;

public class Commitment
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ItemsCommitted { get; set; }

    public int ItemsPrinted { get; set; }

    public int ItemsSent { get; set; }

    [MaxLength(2000)]
    public string? TrackingIds { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool IsArchived { get; set; }
}
