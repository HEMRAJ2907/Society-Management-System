using Microsoft.EntityFrameworkCore;
using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.AuthService.Data;

/// <summary>
/// Database context for Authentication Service.
/// Handles User, Role, RefreshToken entities.
/// </summary>
public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);

            // Ignore Resident navigation property to prevent circular dependencies and unwanted tables in Auth DB
            entity.Ignore(e => e.Resident);

            // Soft delete filter
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.NormalizedName).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.NormalizedName).HasMaxLength(50).IsRequired();

            // Soft delete filter
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // UserRole configuration (junction table)
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("user_roles");
            entity.HasKey(e => new { e.UserId, e.RoleId });

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // RefreshToken configuration
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Token).IsUnique();
            entity.Property(e => e.Token).IsRequired();

            entity.HasOne(e => e.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Soft delete filter
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Seed default roles
        SeedRoles(modelBuilder);
    }

    private void SeedRoles(ModelBuilder modelBuilder)
    {
        var adminRole = new Role
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = RoleNames.Admin,
            NormalizedName = RoleNames.Admin.ToUpper(),
            Description = "Administrator with full access",
            CreatedAt = DateTime.UtcNow
        };

        var residentRole = new Role
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = RoleNames.Resident,
            NormalizedName = RoleNames.Resident.ToUpper(),
            Description = "Resident user with limited access",
            CreatedAt = DateTime.UtcNow
        };

        var guardRole = new Role
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = RoleNames.Guard,
            NormalizedName = RoleNames.Guard.ToUpper(),
            Description = "Security guard with entry/exit management access",
            CreatedAt = DateTime.UtcNow
        };

        var superAdminRole = new Role
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Name = RoleNames.SuperAdmin,
            NormalizedName = RoleNames.SuperAdmin.ToUpper(),
            Description = "Super administrator with complete system access",
            CreatedAt = DateTime.UtcNow
        };

        modelBuilder.Entity<Role>().HasData(adminRole, residentRole, guardRole, superAdminRole);
    }
}
