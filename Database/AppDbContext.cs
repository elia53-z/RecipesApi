using Microsoft.EntityFrameworkCore;
using RecipesApi.Models;

namespace RecipesApi.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recipe>(entity =>
        {
            // Precision for decimal fields
            entity.Property(x => x.BatchSize).HasPrecision(18, 3);
            entity.Property(x => x.Loss).HasPrecision(5, 2);

            // Basic constraints
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);

            // Check constraints (EF Core 10+: configure on table builder to avoid obsolete API)
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Recipes_BatchSize_Positive", "\"BatchSize\" > 0");
                t.HasCheckConstraint("CK_Recipes_Loss_Range", "\"Loss\" >= 0 AND \"Loss\" <= 100");
                t.HasCheckConstraint("CK_Recipes_Name_Not_Empty", "length(trim(\"Name\")) > 0");
            });

            // Indexes
            entity.HasIndex(x => x.Status);
            entity.HasIndex(x => x.Name);
        });
    }
}