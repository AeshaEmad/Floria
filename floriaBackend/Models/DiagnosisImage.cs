using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace floriaBackend.Models;

public class DiagnosisImage
{
    public int Id { get; set; }

    public int PlantDiagnosisId { get; set; }

    [Required]
    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(PlantDiagnosisId))]
    public PlantDiagnosis PlantDiagnosis { get; set; } = null!;
}
