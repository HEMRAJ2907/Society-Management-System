using Microsoft.EntityFrameworkCore;
using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.SocietyService.Data;

/// <summary>
/// Database context for Society Service.
/// Handles Society, Building, Unit, Resident entities.
/// </summary>
public class SocietyDbContext : DbContext
{
    public SocietyDbContext(DbContextOptions<SocietyDbContext> options) : base(options)
    {
    }

    public DbSet<Society> Societies => Set<Society>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Resident> Residents => Set<Resident>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Society configuration
        modelBuilder.Entity<Society>(entity =>
        {
            entity.ToTable("societies");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(500).IsRequired();
            entity.Property(e => e.City).HasMaxLength(100).IsRequired();
            entity.Property(e => e.State).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Country).HasMaxLength(100).IsRequired();

            // Soft delete filter
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Building configuration
        modelBuilder.Entity<Building>(entity =>
        {
            entity.ToTable("buildings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();

            entity.HasOne(e => e.Society)
                .WithMany(s => s.Buildings)
                .HasForeignKey(e => e.SocietyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Unit configuration
        modelBuilder.Entity<Unit>(entity =>
        {
            entity.ToTable("units");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitNumber).HasMaxLength(20).IsRequired();

            entity.HasOne(e => e.Building)
                .WithMany(b => b.Units)
                .HasForeignKey(e => e.BuildingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint: UnitNumber per Building
            entity.HasIndex(e => new { e.BuildingId, e.UnitNumber }).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Resident configuration
        modelBuilder.Entity<Resident>(entity =>
        {
            entity.ToTable("residents");
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Society)
                .WithMany(s => s.Residents)
                .HasForeignKey(e => e.SocietyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Unit)
                .WithMany(u => u.Residents)
                .HasForeignKey(e => e.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index for UserId (reference to Auth service)
            entity.HasIndex(e => e.UserId);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            // Map to the same table name as AuthService, but EXCLUDE it from migrations
            // This ensures SocietyService assumes the table exists (managed by AuthService)
            entity.ToTable("users", t => t.ExcludeFromMigrations());

            entity.Ignore(u => u.UserRoles);
            entity.Ignore(u => u.RefreshTokens);
        });
    }
}
