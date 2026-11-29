using System.ComponentModel.DataAnnotations;

namespace floriaBackend.Models;

public class PlantCategory
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public ICollection<Plant> Plants { get; set; } = new List<Plant>();
}
