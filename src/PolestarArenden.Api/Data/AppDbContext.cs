using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Workshop>(entity =>
        {
            entity.Property(w => w.Name).HasMaxLength(100).IsRequired();
            entity.Property(w => w.City).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(200).IsRequired();
            entity.Property(u => u.Name).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(30).IsRequired();

            entity.HasOne(u => u.Workshop)
                  .WithMany(w => w.Users)
                  .HasForeignKey(u => u.WorkshopId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}