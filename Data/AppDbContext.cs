using DotNET10Goal.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNET10Goal.Data;

public class AppDbContext : DbContext
{
    public const string HideDeleted = "HideDeleted";
    public const string HideDiscontinued = "HideDiscontinued";

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.HasIndex(x => x.Name);

            // two filters so we can turn one off without losing the other
            e.HasQueryFilter(HideDeleted, x => !x.IsDeleted);
            e.HasQueryFilter(HideDiscontinued, x => !x.IsDiscontinued);
        });

        modelBuilder.Entity<Review>(e =>
        {
            e.Property(x => x.Comment).HasMaxLength(500);
        });
    }
}
