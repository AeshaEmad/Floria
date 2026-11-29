using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using floriaBackend.Enums;

namespace floriaBackend.Models;

public class Plant
{
    public int Id { get; set; }

    public int PlantCategoryId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ScientificName { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(200)]
    public string? SunlightRequirement { get; set; }

    [MaxLength(200)]
    public string? WateringRequirement { get; set; }

    [MaxLength(200)]
    public string? SoilType { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? TemperatureMin { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? TemperatureMax { get; set; }

    public DifficultyLevel DifficultyLevel { get; set; }

    [ForeignKey(nameof(PlantCategoryId))]
    public PlantCategory PlantCategory { get; set; } = null!;

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<PlantDiseaseMapping> DiseaseMappings { get; set; } = new List<PlantDiseaseMapping>();
    public ICollection<PlantDiagnosis> Diagnoses { get; set; } = new List<PlantDiagnosis>();
    public ICollection<UserPlant> UserPlants { get; set; } = new List<UserPlant>();
}
