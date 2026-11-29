using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using floriaBackend.Enums;

namespace floriaBackend.Models;

public class DiagnosisResult
{
    public int Id { get; set; }

    public int PlantDiagnosisId { get; set; }

    public int? PlantDiseaseId { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal ConfidenceScore { get; set; }

    public DiseaseSeverity? Severity { get; set; }

    public bool IsHealthy { get; set; }

    [MaxLength(2000)]
    public string? Explanation { get; set; }

    [MaxLength(2000)]
    public string? TreatmentRecommendation { get; set; }

    [ForeignKey(nameof(PlantDiagnosisId))]
    public PlantDiagnosis PlantDiagnosis { get; set; } = null!;

    [ForeignKey(nameof(PlantDiseaseId))]
    public PlantDisease? PlantDisease { get; set; }
}
