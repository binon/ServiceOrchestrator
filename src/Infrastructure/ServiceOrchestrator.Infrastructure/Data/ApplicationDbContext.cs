namespace ServiceOrchestrator.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using ServiceOrchestrator.Domain.Entities;

/// <summary>
/// Application database context for managing tenants and other entities.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            entity.HasIndex(e => e.Name)
                .IsUnique();
            entity.Property(e => e.Description)
                .HasMaxLength(500);
            entity.Property(e => e.ConnectionString)
                .IsRequired()
                .HasMaxLength(1000);
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(200);
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(50);
            entity.Property(e => e.Address)
                .HasMaxLength(500);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(100);
        });
    }
}
