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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Demographic>()
            .HasIndex(d => d.UserId)
            .IsUnique();
    }
}