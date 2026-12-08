using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Case> Cases => Set<Case>();
    public DbSet<CaseEvent> CaseEvents => Set<CaseEvent>();
    public DbSet<Decision> Decisions => Set<Decision>();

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

        modelBuilder.Entity<Case>(entity =>
        {
            // Ärendenumren börjar på 1001.
            entity.Property(c => c.Id).UseIdentityColumn(seed: 1001);

            entity.Property(c => c.Vin).HasMaxLength(17).IsRequired();
            entity.Property(c => c.CarModel).HasMaxLength(50).IsRequired();
            entity.Property(c => c.FaultType).HasMaxLength(50).IsRequired();
            entity.Property(c => c.FaultDescription).HasMaxLength(2000).IsRequired();
            entity.Property(c => c.EstimatedCost).HasPrecision(10, 2);
            entity.Property(c => c.ProposedType).HasMaxLength(20).IsRequired();
            entity.Property(c => c.DecidedType).HasMaxLength(20);
            entity.Property(c => c.Status).HasMaxLength(30).IsRequired();

            entity.HasIndex(c => c.Vin);
            entity.HasIndex(c => c.Status);

            entity.HasOne(c => c.Workshop)
                  .WithMany()
                  .HasForeignKey(c => c.WorkshopId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.CreatedBy)
                  .WithMany()
                  .HasForeignKey(c => c.CreatedById)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CaseEvent>(entity =>
        {
            entity.Property(e => e.FromStatus).HasMaxLength(30);
            entity.Property(e => e.ToStatus).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Note).HasMaxLength(500);

            entity.HasOne(e => e.Case)
                  .WithMany(c => c.Events)
                  .HasForeignKey(e => e.CaseId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Decision>(entity =>
        {
            entity.Property(d => d.Outcome).HasMaxLength(30).IsRequired();
            entity.Property(d => d.Type).HasMaxLength(20).IsRequired();
            entity.Property(d => d.ApprovedAmount).HasPrecision(10, 2);
            entity.Property(d => d.Motivation).HasMaxLength(2000).IsRequired();

            // Beslut tas aldrig bort, därför Restrict överallt.
            entity.HasOne(d => d.Case)
                  .WithMany(c => c.Decisions)
                  .HasForeignKey(d => d.CaseId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Handler)
                  .WithMany()
                  .HasForeignKey(d => d.HandlerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.TeamLeader)
                  .WithMany()
                  .HasForeignKey(d => d.TeamLeaderId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}