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
        }
    }
}
