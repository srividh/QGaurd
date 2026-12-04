using Microsoft.EntityFrameworkCore;
using QGaurd.Contracts;
using QGaurd.Data;
using QGaurd.Models;

namespace QGaurd.Services
{
    public class CarService : ICarService
    {
        private readonly QGaurdDbContext _dbContext;

        public CarService(QGaurdDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<Car>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Cars
                .AsNoTracking()
                .OrderByDescending(car => car.CreatedAtUtc)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<Car?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Cars
                .AsNoTracking()
                .FirstOrDefaultAsync(existingCar => existingCar.Id == id, cancellationToken);
        }

        public async Task<Car> CreateAsync(CreateCarRequest request, CancellationToken cancellationToken = default)
        {
            var car = new Car
            {
                Id = Guid.NewGuid(),
                Vin = request.Vin.Trim(),
                RegistrationNumber = request.RegistrationNumber.Trim(),
                OwnerName = request.OwnerName.Trim(),
                Status = CarStatus.Registered,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            _dbContext.Cars.Add(car);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return car;
        }

        public async Task<Car?> UpdateStatusAsync(Guid id, UpdateCarStatusRequest request, CancellationToken cancellationToken = default)
        {
            var car = await _dbContext.Cars.FirstOrDefaultAsync(existingCar => existingCar.Id == id, cancellationToken);
            if (car is null)
            {
                return null;
            }

            car.Status = request.Status;
            car.UpdatedAtUtc = DateTimeOffset.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return car;
        }
    }
}
