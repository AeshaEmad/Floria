using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace floriaBackend.Models;

public class PlantDiagnosis
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int? PlantId { get; set; }

    public DateTime DiagnosisDate { get; set; } = DateTime.UtcNow;

    [MaxLength(200)]
    public string? GeneralStatus { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    [ForeignKey(nameof(PlantId))]
    public Plant? Plant { get; set; }

    public ICollection<DiagnosisImage> Images { get; set; } = new List<DiagnosisImage>();
    public ICollection<DiagnosisResult> Results { get; set; } = new List<DiagnosisResult>();
}
