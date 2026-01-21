using Microsoft.EntityFrameworkCore;
using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.EntryExitService.Data;

/// <summary>
/// Database context for Entry/Exit Service.
/// Handles EntryExitLog entities.
/// </summary>
public class EntryExitDbContext : DbContext
{
    public EntryExitDbContext(DbContextOptions<EntryExitDbContext> options) : base(options)
    {
    }

    public DbSet<EntryExitLog> EntryExitLogs => Set<EntryExitLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // EntryExitLog configuration
        modelBuilder.Entity<EntryExitLog>(entity =>
        {
            entity.ToTable("entry_exit_logs");
            entity.HasKey(e => e.Id);

            // Indexes for common queries
            entity.HasIndex(e => e.ResidentId);
            entity.HasIndex(e => e.SocietyId);
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => new { e.SocietyId, e.Timestamp });
            entity.HasIndex(e => new { e.ResidentId, e.Timestamp });

            entity.Property(e => e.LogType).IsRequired();
            entity.Property(e => e.Timestamp).IsRequired();
            entity.Property(e => e.GateName).HasMaxLength(100);
            entity.Property(e => e.Purpose).HasMaxLength(255);
            entity.Property(e => e.VehicleNumber).HasMaxLength(20);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PhotoUrl).HasMaxLength(500);

            // Soft delete filter
            entity.HasQueryFilter(e => !e.IsDeleted);

            // Ignore navigation to Resident (managed by Society Service)
            entity.Ignore(e => e.Resident);
        });
    }
}
