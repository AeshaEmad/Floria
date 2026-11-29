using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace floriaBackend.Models;

public class PostComment
{
    public int Id { get; set; }

    public int PostId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int? ParentCommentId { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(PostId))]
    public Post Post { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    [ForeignKey(nameof(ParentCommentId))]
    public PostComment? ParentComment { get; set; }

    public ICollection<PostComment> Replies { get; set; } = new List<PostComment>();
}
