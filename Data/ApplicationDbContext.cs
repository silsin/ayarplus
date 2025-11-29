using Microsoft.EntityFrameworkCore;
using AyarPlusContactAPI.Models.Entities;
using AyarPlusContactAPI.Models.Common;

namespace AyarPlusContactAPI.Data;

/// <summary>
/// Application database context with soft delete support
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Contact> Contacts { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Contact entity
        modelBuilder.Entity<Contact>(entity =>
        {
            // Create indexes for frequently queried fields
            entity.HasIndex(e => e.Email);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.CompanyId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.IsDeleted);

            // Configure default values
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);
        });

        // Global query filter for soft delete
        modelBuilder.Entity<Contact>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override int SaveChanges()
    {
        HandleSoftDelete();
        HandleAuditFields();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        HandleSoftDelete();
        HandleAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void HandleSoftDelete()
    {
        var deletedEntities = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Deleted && e.Entity is ISoftDeletable);

        foreach (var entry in deletedEntities)
        {
            entry.State = EntityState.Modified;
            var entity = (ISoftDeletable)entry.Entity;
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
        }
    }

    private void HandleAuditFields()
    {
        var modifiedEntities = ChangeTracker.Entries<Contact>()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in modifiedEntities)
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}
