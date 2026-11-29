using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace floriaBackend.Models;

[PrimaryKey(nameof(PlantId), nameof(PlantDiseaseId))]
public class PlantDiseaseMapping
{
    public int PlantId { get; set; }

    public int PlantDiseaseId { get; set; }

    [ForeignKey(nameof(PlantId))]
    public Plant Plant { get; set; } = null!;

    [ForeignKey(nameof(PlantDiseaseId))]
    public PlantDisease PlantDisease { get; set; } = null!;
}
