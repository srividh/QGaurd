using QGaurd.Contracts;
using QGaurd.Models;

namespace QGaurd.Services
{
    public interface ICarService
    {
        Task<IReadOnlyCollection<Car>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Car?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<Car> CreateAsync(CreateCarRequest request, CancellationToken cancellationToken = default);

        Task<Car?> UpdateStatusAsync(Guid id, UpdateCarStatusRequest request, CancellationToken cancellationToken = default);
    }
}
