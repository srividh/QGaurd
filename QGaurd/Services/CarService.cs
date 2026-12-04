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
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                Severity = request.Severity!.Value,
                Plant = request.Plant.Trim(),
                Line = request.Line.Trim(),
                PartNumber = request.PartNumber.Trim(),
                DueDate = request.DueDate!.Value,
                OwnerName = request.OwnerName.Trim(),
                ApproverName = request.ApproverName.Trim(),
                Status = CarStatus.Draft,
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

            if (request.Status is not { } targetStatus || !Enum.IsDefined(targetStatus))
            {
                throw new CarWorkflowException("A valid CAR status is required.");
            }

            if (!IsAllowedTransition(car.Status, targetStatus))
            {
                throw new CarWorkflowException($"The status transition from {car.Status} to {targetStatus} is not allowed.");
            }

            switch (targetStatus)
            {
                case CarStatus.Containment:
                    car.ContainmentAction = RequireText(request.ContainmentAction, "Containment action");
                    break;
                case CarStatus.RootCauseAnalysis:
                    car.RootCause = RequireText(request.RootCause, "Root cause");
                    break;
                case CarStatus.CorrectiveAction:
                    if (car.Status == CarStatus.Verification)
                    {
                        car.VerificationNotes = RequireText(request.VerificationNotes, "Rejection reason");
                        if (!string.IsNullOrWhiteSpace(request.CorrectiveAction))
                        {
                            car.CorrectiveAction = request.CorrectiveAction.Trim();
                        }
                    }
                    else
                    {
                        car.CorrectiveAction = RequireText(request.CorrectiveAction, "Corrective action");
                    }
                    break;
                case CarStatus.Closed:
                    car.VerificationNotes = RequireText(request.VerificationNotes, "Verification notes");
                    break;
            }

            car.Status = targetStatus;
            car.UpdatedAtUtc = DateTimeOffset.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return car;
        }

        private static bool IsAllowedTransition(CarStatus currentStatus, CarStatus targetStatus)
        {
            return (currentStatus, targetStatus) switch
            {
                (CarStatus.Draft, CarStatus.Open) => true,
                (CarStatus.Open, CarStatus.Containment) => true,
                (CarStatus.Containment, CarStatus.RootCauseAnalysis) => true,
                (CarStatus.RootCauseAnalysis, CarStatus.CorrectiveAction) => true,
                (CarStatus.CorrectiveAction, CarStatus.Verification) => true,
                (CarStatus.Verification, CarStatus.CorrectiveAction) => true,
                (CarStatus.Verification, CarStatus.Closed) => true,
                _ => false
            };
        }

        private static string RequireText(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new CarWorkflowException($"{fieldName} is required for this status transition.");
            }

            return value.Trim();
        }
    }

    public sealed class CarWorkflowException : Exception
    {
        public CarWorkflowException(string message)
            : base(message)
        {
        }
    }
}
