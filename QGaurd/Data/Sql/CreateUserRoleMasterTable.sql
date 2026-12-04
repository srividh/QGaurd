IF OBJECT_ID(N'dbo.UserRoleMaster', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.UserRoleMaster
	(
		RoleId INT NOT NULL CONSTRAINT PK_UserRoleMaster PRIMARY KEY,
		RoleName NVARCHAR(50) NOT NULL,
		Description NVARCHAR(250) NOT NULL,
		IsActive BIT NOT NULL CONSTRAINT DF_UserRoleMaster_IsActive DEFAULT (1),
		CreatedAtUtc DATETIMEOFFSET NOT NULL,
		CONSTRAINT UQ_UserRoleMaster_RoleName UNIQUE (RoleName)
	);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.UserRoleMaster WHERE RoleId = 1)
	INSERT INTO dbo.UserRoleMaster (RoleId, RoleName, Description, IsActive, CreatedAtUtc)
	VALUES (1, N'Initiator', N'Creates and submits quality governance records.', 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.UserRoleMaster WHERE RoleId = 2)
	INSERT INTO dbo.UserRoleMaster (RoleId, RoleName, Description, IsActive, CreatedAtUtc)
	VALUES (2, N'Owner', N'Owns assigned quality governance work and provides updates.', 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.UserRoleMaster WHERE RoleId = 3)
	INSERT INTO dbo.UserRoleMaster (RoleId, RoleName, Description, IsActive, CreatedAtUtc)
	VALUES (3, N'Approver', N'Reviews and approves or rejects submitted work.', 1, SYSUTCDATETIME());
