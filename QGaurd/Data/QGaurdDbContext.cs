using Microsoft.EntityFrameworkCore;
using QGaurd.Models;

namespace QGaurd.Data
{
    public class QGaurdDbContext : DbContext
    {
        public QGaurdDbContext(DbContextOptions<QGaurdDbContext> options)
            : base(options)
        {
        }

        public DbSet<Car> Cars => Set<Car>();

        public DbSet<Audit> Audits => Set<Audit>();

        public DbSet<Notification> Notifications => Set<Notification>();

        public DbSet<UserRole> UserRoleMaster => Set<UserRole>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>(entity =>
            {
                entity.HasKey(car => car.Id);
                entity.Property(car => car.Title).IsRequired().HasMaxLength(200);
                entity.Property(car => car.Description).IsRequired().HasMaxLength(2000);
                entity.Property(car => car.Severity).HasConversion<string>().HasMaxLength(32);
                entity.Property(car => car.Plant).IsRequired().HasMaxLength(100);
                entity.Property(car => car.Line).IsRequired().HasMaxLength(100);
                entity.Property(car => car.PartNumber).IsRequired().HasMaxLength(100);
                entity.Property(car => car.DueDate).IsRequired();
                entity.Property(car => car.OwnerName).IsRequired().HasMaxLength(100);
                entity.Property(car => car.ApproverName).IsRequired().HasMaxLength(100);
                entity.Property(car => car.ContainmentAction).HasMaxLength(2000);
                entity.Property(car => car.RootCause).HasMaxLength(2000);
                entity.Property(car => car.CorrectiveAction).HasMaxLength(2000);
                entity.Property(car => car.VerificationNotes).HasMaxLength(2000);
                entity.Property(car => car.Status).HasConversion<string>().HasMaxLength(32);
                entity.Property(car => car.CreatedAtUtc).IsRequired();
            });

            modelBuilder.Entity<Audit>(entity =>
            {
                entity.ToTable("Audits");
                entity.HasKey(audit => audit.AuditId);
                entity.HasIndex(audit => audit.AuditCode).IsUnique();
                entity.HasIndex(audit => audit.Status);
                entity.HasIndex(audit => audit.RiskLevel);
                entity.HasIndex(audit => audit.DueDate);
                entity.Property(audit => audit.AuditCode).IsRequired().HasMaxLength(50);
                entity.Property(audit => audit.AuditName).IsRequired().HasMaxLength(200);
                entity.Property(audit => audit.AuditType).HasConversion<string>().HasMaxLength(32);
                entity.Property(audit => audit.Department).IsRequired().HasMaxLength(100);
                entity.Property(audit => audit.ProjectName).IsRequired().HasMaxLength(200);
                entity.Property(audit => audit.AuditorName).IsRequired().HasMaxLength(150);
                entity.Property(audit => audit.PlannedDate).IsRequired();
                entity.Property(audit => audit.DueDate).IsRequired();
                entity.Property(audit => audit.RiskLevel).HasConversion<string>().HasMaxLength(32);
                entity.Property(audit => audit.ComplianceScore).HasPrecision(5, 2);
                entity.Property(audit => audit.Status).HasConversion<string>().HasMaxLength(32);
                entity.Property(audit => audit.Remarks).HasMaxLength(2000);
                entity.Property(audit => audit.CreatedBy).IsRequired().HasMaxLength(150);
                entity.Property(audit => audit.CreatedDate).IsRequired();
                entity.Property(audit => audit.ModifiedBy).HasMaxLength(150);
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("Notifications");
                entity.HasKey(notification => notification.NotificationId);
                entity.HasIndex(notification => new { notification.RecipientId, notification.CreatedAtUtc });
                entity.HasIndex(notification => new { notification.RecipientId, notification.IsRead });
                entity.Property(notification => notification.RecipientName).IsRequired().HasMaxLength(150);
                entity.Property(notification => notification.Title).IsRequired().HasMaxLength(200);
                entity.Property(notification => notification.Message).IsRequired().HasMaxLength(2000);
                entity.Property(notification => notification.Type).HasConversion<string>().HasMaxLength(32);
                entity.Property(notification => notification.ActionUrl).HasMaxLength(500);
                entity.Property(notification => notification.CreatedAtUtc).IsRequired();
                entity.Property(notification => notification.CreatedBy).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRoleMaster");
                entity.HasKey(role => role.RoleId);
                entity.HasIndex(role => role.RoleName).IsUnique();
                entity.Property(role => role.RoleName).IsRequired().HasMaxLength(50);
                entity.Property(role => role.Description).IsRequired().HasMaxLength(250);
                entity.Property(role => role.IsActive).IsRequired();
                entity.Property(role => role.CreatedAtUtc).IsRequired();
            });
        }
    }
}
