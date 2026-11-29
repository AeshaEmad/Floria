using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace floriaBackend.Models;

public class UserPlant
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int PlantId { get; set; }

    [MaxLength(100)]
    public string? Nickname { get; set; }

    [MaxLength(500)]
    public string? PlantImageUrl { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    [ForeignKey(nameof(PlantId))]
    public Plant Plant { get; set; } = null!;

    public ICollection<CareSchedule> CareSchedules { get; set; } = new List<CareSchedule>();
    public ICollection<CareLog> CareLogs { get; set; } = new List<CareLog>();
}
