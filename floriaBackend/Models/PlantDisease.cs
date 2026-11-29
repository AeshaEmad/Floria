using System.ComponentModel.DataAnnotations;

namespace floriaBackend.Models;

public class PlantDisease
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Symptoms { get; set; }

    [MaxLength(2000)]
    public string? Prevention { get; set; }

    public ICollection<PlantDiseaseMapping> PlantMappings { get; set; } = new List<PlantDiseaseMapping>();
    public ICollection<DiagnosisResult> DiagnosisResults { get; set; } = new List<DiagnosisResult>();
}
