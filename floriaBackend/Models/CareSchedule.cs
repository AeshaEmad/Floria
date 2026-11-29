using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using floriaBackend.Enums;

namespace floriaBackend.Models;

public class CareSchedule
{
    public int Id { get; set; }

    public int UserPlantId { get; set; }

    public CareTaskType TaskType { get; set; }

    [Required]
    [MaxLength(100)]
    public string Frequency { get; set; } = string.Empty;

    public DateTime NextDueDate { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(UserPlantId))]
    public UserPlant UserPlant { get; set; } = null!;
}
