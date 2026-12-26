using Microsoft.EntityFrameworkCore;
using UrbanCRM.Domain.Entities;

namespace UrbanCRM.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<StaffUser> StaffUsers => Set<StaffUser>();
    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Communication> Communications => Set<Communication>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<GrantCall> GrantCalls => Set<GrantCall>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // StaffUser
        modelBuilder.Entity<StaffUser>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(150);
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(50);
        });

        // Business
        modelBuilder.Entity<Business>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Category).HasMaxLength(100);
            entity.Property(x => x.City).HasMaxLength(100);
            entity.Property(x => x.Phone).HasMaxLength(50);
            entity.Property(x => x.Email).HasMaxLength(150);
        });

        // Contact
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            entity.Property(x => x.JobTitle).HasMaxLength(100);
            entity.Property(x => x.Email).HasMaxLength(150);
            entity.Property(x => x.Phone).HasMaxLength(50);

            entity.HasOne(x => x.Business)
                  .WithMany(b => b.Contacts)
                  .HasForeignKey(x => x.BusinessId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Lead
        modelBuilder.Entity<Lead>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Source).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Stage).HasConversion<string>().HasMaxLength(50);

            entity.HasOne(x => x.Business)
                  .WithMany(b => b.Leads)
                  .HasForeignKey(x => x.BusinessId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Communication
        modelBuilder.Entity<Communication>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Description).IsRequired();
            entity.Property(x => x.Channel).HasConversion<string>().HasMaxLength(50);

            entity.HasOne(x => x.Business)
                  .WithMany(b => b.Communications)
                  .HasForeignKey(x => x.BusinessId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.CreatedBy)
                  .WithMany()
                  .HasForeignKey(x => x.CreatedByStaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Activity (Task)
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);

            entity.HasOne(x => x.Business)
                  .WithMany(b => b.Activities)
                  .HasForeignKey(x => x.BusinessId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.AssignedTo)
                  .WithMany()
                  .HasForeignKey(x => x.AssignedToStaffId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // GrantCall
        modelBuilder.Entity<GrantCall>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(250);
            entity.Property(x => x.Funder).HasMaxLength(150);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
        });
    }
}