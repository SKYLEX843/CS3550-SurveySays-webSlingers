// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SurveySays.Models.DbModels;

namespace SurveySays.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<GroceryItem> GroceryItems => Set<GroceryItem>();
    public DbSet<Demographic> Demographics => Set<Demographic>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Response> Responses => Set<Response>();
    public DbSet<CanonicalCategory> CanonicalCategories => Set<CanonicalCategory>();
    public DbSet<ResponseCategoryAssignment> ResponseCategoryAssignments
        => Set<ResponseCategoryAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Demographic>()
            .HasIndex(d => d.UserId)
            .IsUnique();

        // Data Annotations on the entity classes configure the keys,
        // lengths, and unique indexes. Delete behavior has no annotation,
        // so it is configured here: a category that still has assigned
        // responses cannot be deleted.
        modelBuilder.Entity<ResponseCategoryAssignment>()
            .HasOne(a => a.CanonicalCategory)
            .WithMany(c => c.Assignments)
            .HasForeignKey(a => a.CanonicalCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
