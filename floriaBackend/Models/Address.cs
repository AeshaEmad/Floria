using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace floriaBackend.Models;

public class Address
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Street { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? BuildingNumber { get; set; }

    [MaxLength(50)]
    public string? ApartmentNumber { get; set; }

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    public bool IsDefault { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
