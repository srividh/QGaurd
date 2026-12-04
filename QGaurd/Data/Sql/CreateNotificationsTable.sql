IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Notifications
	(
		NotificationId UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Notifications PRIMARY KEY,
		RecipientId UNIQUEIDENTIFIER NOT NULL,
		RecipientName NVARCHAR(150) NOT NULL,
		Title NVARCHAR(200) NOT NULL,
		Message NVARCHAR(2000) NOT NULL,
		Type NVARCHAR(32) NOT NULL,
		ActionUrl NVARCHAR(500) NULL,
		IsRead BIT NOT NULL CONSTRAINT DF_Notifications_IsRead DEFAULT (0),
		CreatedAtUtc DATETIMEOFFSET NOT NULL,
		ReadAtUtc DATETIMEOFFSET NULL,
		CreatedBy NVARCHAR(150) NOT NULL,
		CONSTRAINT CK_Notifications_Type CHECK (Type IN (N'Information', N'Success', N'Warning', N'Error')),
		CONSTRAINT CK_Notifications_ReadAt CHECK ((IsRead = 0 AND ReadAtUtc IS NULL) OR (IsRead = 1 AND ReadAtUtc IS NOT NULL))
	);

	CREATE INDEX IX_Notifications_RecipientId_CreatedAtUtc
		ON dbo.Notifications (RecipientId, CreatedAtUtc DESC);
	CREATE INDEX IX_Notifications_RecipientId_IsRead
		ON dbo.Notifications (RecipientId, IsRead);
END;
