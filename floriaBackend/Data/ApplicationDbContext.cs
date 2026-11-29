using floriaBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace floriaBackend.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Address> Addresses { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<ProductReview> ProductReviews { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<WishlistItem> WishlistItems { get; set; }

    public DbSet<PlantCategory> PlantCategories { get; set; }
    public DbSet<Plant> Plants { get; set; }
    public DbSet<PlantDisease> PlantDiseases { get; set; }
    public DbSet<PlantDiseaseMapping> PlantDiseaseMappings { get; set; }
    public DbSet<PlantDiagnosis> PlantDiagnoses { get; set; }
    public DbSet<DiagnosisImage> DiagnosisImages { get; set; }
    public DbSet<DiagnosisResult> DiagnosisResults { get; set; }

    public DbSet<UserPlant> UserPlants { get; set; }
    public DbSet<CareSchedule> CareSchedules { get; set; }
    public DbSet<CareLog> CareLogs { get; set; }

    public DbSet<Post> Posts { get; set; }
    public DbSet<PostImage> PostImages { get; set; }
    public DbSet<PostComment> PostComments { get; set; }
    public DbSet<PostLike> PostLikes { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // One-to-one relationships
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Cart)
            .WithOne(c => c.User)
            .HasForeignKey<Cart>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Wishlist)
            .WithOne(w => w.User)
            .HasForeignKey<Wishlist>(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Composite primary keys
        builder.Entity<PlantDiseaseMapping>()
            .HasKey(m => new { m.PlantId, m.PlantDiseaseId });

        builder.Entity<PostLike>()
            .HasKey(l => new { l.PostId, l.UserId });

        // Self-referencing comment replies
        builder.Entity<PostComment>()
            .HasOne(c => c.ParentComment)
            .WithMany(c => c.Replies)
            .HasForeignKey(c => c.ParentCommentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Delete behaviors to prevent multiple cascade paths
        builder.Entity<PostComment>()
            .HasOne(c => c.User)
            .WithMany(u => u.PostComments)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<PostLike>()
            .HasOne(l => l.User)
            .WithMany(u => u.PostLikes)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.Address)
            .WithMany(a => a.Orders)
            .HasForeignKey(o => o.AddressId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ProductReview>()
            .HasOne(r => r.User)
            .WithMany(u => u.ProductReviews)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Product>()
            .HasOne(p => p.Plant)
            .WithMany(pl => pl.Products)
            .HasForeignKey(p => p.PlantId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Plant>()
            .HasOne(p => p.PlantCategory)
            .WithMany(c => c.Plants)
            .HasForeignKey(p => p.PlantCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<PlantDiagnosis>()
            .HasOne(d => d.Plant)
            .WithMany(p => p.Diagnoses)
            .HasForeignKey(d => d.PlantId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<DiagnosisResult>()
            .HasOne(r => r.PlantDisease)
            .WithMany(d => d.DiagnosisResults)
            .HasForeignKey(r => r.PlantDiseaseId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<UserPlant>()
            .HasOne(up => up.Plant)
            .WithMany(p => p.UserPlants)
            .HasForeignKey(up => up.PlantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
