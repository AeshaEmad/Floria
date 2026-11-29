using System.ComponentModel.DataAnnotations.Schema;

namespace floriaBackend.Models;

public class WishlistItem
{
    public int Id { get; set; }

    public int WishlistId { get; set; }

    public int ProductId { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(WishlistId))]
    public Wishlist Wishlist { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;
}
