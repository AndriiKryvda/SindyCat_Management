using System.ComponentModel.DataAnnotations;

namespace PrintTracker.Api.Models;

public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Screenshot image stored as binary in DB.</summary>
    public byte[]? ScreenshotData { get; set; }

    [MaxLength(50)]
    public string? ScreenshotContentType { get; set; }

    /// <summary>URL / link to the ZIP with 3D model files.</summary>
    [MaxLength(1000)]
    public string? ModelFileLink { get; set; }

    public string? Description { get; set; }

    public int TotalItems { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? EtaDate { get; set; }

    public ICollection<Commitment> Commitments { get; set; } = new List<Commitment>();

    // Computed helpers (not mapped to DB)
    public int ItemsTaken => Commitments?.Sum(c => c.ItemsCommitted) ?? 0;
    public int ItemsSent => Commitments?.Sum(c => c.ItemsSent) ?? 0;
}
