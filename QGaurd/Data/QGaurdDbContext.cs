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
                entity.Property(car => car.Vin).IsRequired().HasMaxLength(32);
                entity.Property(car => car.RegistrationNumber).IsRequired().HasMaxLength(20);
                entity.Property(car => car.OwnerName).IsRequired().HasMaxLength(100);
                entity.Property(car => car.Status).HasConversion<string>().HasMaxLength(32);
                entity.Property(car => car.CreatedAtUtc).IsRequired();
                entity.HasIndex(car => car.Vin).IsUnique();
                entity.HasIndex(car => car.RegistrationNumber).IsUnique();
            });
        }
    }
}
