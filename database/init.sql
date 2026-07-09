-- ============================================================
-- Notification Service — Database Initialization Script
-- Target: SQL Server
-- ============================================================
-- This script creates the database and applies the initial
-- schema. For production, use EF Core Migrations instead.
-- This file is for reference/documentation purposes.
-- ============================================================

-- Create the database (run separately if needed)
-- CREATE DATABASE NotificationDb;
-- GO

USE NotificationDb;
GO

-- ============================================================
-- EF Core Migrations History Table
-- (Created automatically by EF Core)
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = '__EFMigrationsHistory')
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId]    NVARCHAR(150) NOT NULL,
        [ProductVersion] NVARCHAR(32)  NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED ([MigrationId])
    );
END
GO

-- ============================================================
-- Table: Notifications
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Notifications')
BEGIN
    CREATE TABLE [dbo].[Notifications] (
        [Id]           UNIQUEIDENTIFIER NOT NULL,
        [ExternalId]   NVARCHAR(256)    NOT NULL,
        [Channel]      NVARCHAR(20)     NOT NULL,
        [Recipient]    NVARCHAR(512)    NOT NULL,
        [Subject]      NVARCHAR(512)    NULL,
        [Body]         NVARCHAR(MAX)    NOT NULL,
        [Status]       NVARCHAR(20)     NOT NULL,
        [RetryCount]   INT              NOT NULL DEFAULT 0,
        [MaxRetries]   INT              NOT NULL DEFAULT 3,
        [CreatedAtUtc] DATETIME2(7)     NOT NULL,
        [UpdatedAtUtc] DATETIME2(7)     NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY CLUSTERED ([Id])
    );

    CREATE UNIQUE INDEX [IX_Notifications_ExternalId]
        ON [dbo].[Notifications] ([ExternalId]);

    CREATE INDEX [IX_Notifications_Status]
        ON [dbo].[Notifications] ([Status]);
END
GO

-- ============================================================
-- Table: NotificationAttempts
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NotificationAttempts')
BEGIN
    CREATE TABLE [dbo].[NotificationAttempts] (
        [Id]              UNIQUEIDENTIFIER NOT NULL,
        [NotificationId]  UNIQUEIDENTIFIER NOT NULL,
        [AttemptNumber]   INT              NOT NULL,
        [Result]          NVARCHAR(20)     NOT NULL,
        [ErrorMessage]    NVARCHAR(2048)   NULL,
        [DurationMs]      BIGINT           NOT NULL DEFAULT 0,
        [AttemptedAtUtc]  DATETIME2(7)     NOT NULL,
        CONSTRAINT [PK_NotificationAttempts] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_NotificationAttempts_Notifications] FOREIGN KEY ([NotificationId])
            REFERENCES [dbo].[Notifications] ([Id]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_NotificationAttempts_NotificationId]
        ON [dbo].[NotificationAttempts] ([NotificationId]);
END
GO

-- ============================================================
-- Table: DeadLetters
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DeadLetters')
BEGIN
    CREATE TABLE [dbo].[DeadLetters] (
        [Id]                  UNIQUEIDENTIFIER NOT NULL,
        [NotificationId]      UNIQUEIDENTIFIER NOT NULL,
        [OriginalChannel]     NVARCHAR(20)     NOT NULL,
        [OriginalRecipient]   NVARCHAR(512)    NOT NULL,
        [OriginalBody]        NVARCHAR(MAX)    NOT NULL,
        [FinalError]          NVARCHAR(2048)   NULL,
        [TotalAttempts]       INT              NOT NULL DEFAULT 0,
        [DeadLetteredAtUtc]   DATETIME2(7)     NOT NULL,
        CONSTRAINT [PK_DeadLetters] PRIMARY KEY CLUSTERED ([Id])
    );

    CREATE INDEX [IX_DeadLetters_NotificationId]
        ON [dbo].[DeadLetters] ([NotificationId]);
END
GO

-- ============================================================
-- Seed data: Optional test notifications for dev/demo
-- Uncomment to insert sample data.
-- ============================================================

/*
INSERT INTO [dbo].[Notifications] ([Id], [ExternalId], [Channel], [Recipient], [Subject], [Body],
                                    [Status], [RetryCount], [MaxRetries], [CreatedAtUtc], [UpdatedAtUtc])
VALUES
    (NEWID(), 'seed-email-001', 'Email', 'user@example.com', 'Welcome',
     'Hello! Welcome to Notification Service.', 'Pending', 0, 3, GETUTCDATE(), GETUTCDATE()),

    (NEWID(), 'seed-sms-001', 'Sms', '+1234567890', NULL,
     'Your verification code is 123456', 'Pending', 0, 3, GETUTCDATE(), GETUTCDATE()),

    (NEWID(), 'seed-push-001', 'Push', 'device-token-abc123', 'New Message',
     'You have a new message from Alice.', 'Pending', 0, 3, GETUTCDATE(), GETUTCDATE());
*/

PRINT 'Notification Service database initialized successfully.';
GO
