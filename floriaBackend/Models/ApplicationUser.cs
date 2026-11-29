using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace floriaBackend.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ProfilePicture { get; set; }

    [MaxLength(1000)]
    public string? Bio { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public Cart? Cart { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();
    public Wishlist? Wishlist { get; set; }
    public ICollection<PlantDiagnosis> PlantDiagnoses { get; set; } = new List<PlantDiagnosis>();
    public ICollection<UserPlant> UserPlants { get; set; } = new List<UserPlant>();
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<PostComment> PostComments { get; set; } = new List<PostComment>();
    public ICollection<PostLike> PostLikes { get; set; } = new List<PostLike>();
}
