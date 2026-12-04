using Microsoft.EntityFrameworkCore;
using QGaurd.Models;

namespace QGaurd.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(QGaurdDbContext dbContext, CancellationToken cancellationToken = default)
        {
            if (await dbContext.Cars.AnyAsync(cancellationToken))
            {
                return;
            }

            dbContext.Cars.Add(new Car
            {
                Id = Guid.NewGuid(),
                Title = "Weld porosity on frame batch AR-1042",
                Description = "Weld porosity found during frame inspection.",
                Severity = CarSeverity.High,
                Plant = "Plant 1",
                Line = "Frame Assembly",
                PartNumber = "AR-1042",
                DueDate = DateTimeOffset.UtcNow.AddDays(7),
                OwnerName = "John",
                ApproverName = "David",
                Status = CarStatus.Draft,
                CreatedAtUtc = DateTimeOffset.UtcNow
            });

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
