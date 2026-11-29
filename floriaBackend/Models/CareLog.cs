using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using floriaBackend.Enums;

namespace floriaBackend.Models;

public class CareLog
{
    public int Id { get; set; }

    public int UserPlantId { get; set; }

    public CareTaskType TaskType { get; set; }

    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(UserPlantId))]
    public UserPlant UserPlant { get; set; } = null!;
}
