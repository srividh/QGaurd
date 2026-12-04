IF OBJECT_ID(N'dbo.Audits', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Audits
	(
		AuditId UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Audits PRIMARY KEY,
		AuditCode NVARCHAR(50) NOT NULL,
		AuditName NVARCHAR(200) NOT NULL,
		AuditType NVARCHAR(32) NOT NULL,
		Department NVARCHAR(100) NOT NULL,
		ProjectName NVARCHAR(200) NOT NULL,
		AuditorId UNIQUEIDENTIFIER NOT NULL,
		AuditorName NVARCHAR(150) NOT NULL,
		PlannedDate DATETIMEOFFSET NOT NULL,
		DueDate DATETIMEOFFSET NOT NULL,
		RiskLevel NVARCHAR(32) NOT NULL,
		ComplianceScore DECIMAL(5, 2) NULL,
		Status NVARCHAR(32) NOT NULL,
		Remarks NVARCHAR(2000) NULL,
		CreatedBy NVARCHAR(150) NOT NULL,
		CreatedDate DATETIMEOFFSET NOT NULL,
		ModifiedBy NVARCHAR(150) NULL,
		ModifiedDate DATETIMEOFFSET NULL,
		CONSTRAINT CK_Audits_AuditType CHECK (AuditType IN (N'Internal', N'External', N'Supplier', N'Regulatory', N'Process')),
		CONSTRAINT CK_Audits_RiskLevel CHECK (RiskLevel IN (N'Low', N'Medium', N'High', N'Critical')),
		CONSTRAINT CK_Audits_Status CHECK (Status IN (N'Draft', N'Submitted', N'Approved', N'Rejected', N'InProgress', N'Closed')),
		CONSTRAINT CK_Audits_ComplianceScore CHECK (ComplianceScore IS NULL OR (ComplianceScore >= 0 AND ComplianceScore <= 100)),
		CONSTRAINT CK_Audits_AuditDates CHECK (PlannedDate <= DueDate)
	);

	CREATE UNIQUE INDEX UX_Audits_AuditCode ON dbo.Audits (AuditCode);
	CREATE INDEX IX_Audits_Status ON dbo.Audits (Status);
	CREATE INDEX IX_Audits_RiskLevel ON dbo.Audits (RiskLevel);
	CREATE INDEX IX_Audits_DueDate ON dbo.Audits (DueDate);
END;
