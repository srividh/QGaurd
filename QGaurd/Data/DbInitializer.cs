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
                Vin = "MAJAXXMRKAFD12345",
                RegistrationNumber = "TG09AB1234",
                OwnerName = "Demo Owner",
                Status = CarStatus.Registered,
                CreatedAtUtc = DateTimeOffset.UtcNow
            });

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
