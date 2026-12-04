using Microsoft.EntityFrameworkCore;
using QGaurd.Models;

namespace QGaurd.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(QGaurdDbContext dbContext, CancellationToken cancellationToken = default)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "IF OBJECT_ID(N'dbo.UserRoleMaster', N'U') IS NULL BEGIN CREATE TABLE dbo.UserRoleMaster (RoleId INT NOT NULL CONSTRAINT PK_UserRoleMaster PRIMARY KEY, RoleName NVARCHAR(50) NOT NULL, Description NVARCHAR(250) NOT NULL, IsActive BIT NOT NULL CONSTRAINT DF_UserRoleMaster_IsActive DEFAULT (1), CreatedAtUtc DATETIMEOFFSET NOT NULL, CONSTRAINT UQ_UserRoleMaster_RoleName UNIQUE (RoleName)); END;",
                cancellationToken);

            var roles = new[]
            {
                new UserRole { RoleId = 1, RoleName = "Initiator", Description = "Creates and submits quality governance records." },
                new UserRole { RoleId = 2, RoleName = "Owner", Description = "Owns assigned quality governance work and provides updates." },
                new UserRole { RoleId = 3, RoleName = "Approver", Description = "Reviews and approves or rejects submitted work." }
            };

            foreach (var role in roles)
            {
                if (!await dbContext.UserRoleMaster.AnyAsync(existingRole => existingRole.RoleId == role.RoleId, cancellationToken))
                {
                    role.CreatedAtUtc = DateTimeOffset.UtcNow;
                    dbContext.UserRoleMaster.Add(role);
                }
            }

            if (!await dbContext.Cars.AnyAsync(cancellationToken))
            {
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
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
