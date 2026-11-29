using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace floriaBackend.Models;

public class PostImage
{
    public int Id { get; set; }

    public int PostId { get; set; }

    [Required]
    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [ForeignKey(nameof(PostId))]
    public Post Post { get; set; } = null!;
}
