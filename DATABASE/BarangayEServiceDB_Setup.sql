/*
    Barangay E-Service System | SQL Server LocalDB setup

    1. In SQL Server Management Studio, connect to (localdb)\MSSQLLocalDB
       using Windows Authentication.
    2. To create the first local demo administrator, set @DemoAdminUsername
       and @DemoAdminPassword below before executing the full script.
       Use a unique classroom-only password. This app revision compares
       passwords as text, so do not use a real or reused password.
       Share this file with both values set to NULL.
    3. Execute this script, then run the app. Sign in with the demo
       administrator or register a resident through the app.

    This script recreates the database structure without copying live data.
    If the database already has application objects, the script leaves
    the existing schema alone. It is not an upgrade script.
*/

USE [master];
GO

IF DB_ID(N'BarangayEServiceDB') IS NULL
BEGIN
    CREATE DATABASE [BarangayEServiceDB] COLLATE SQL_Latin1_General_CP1_CI_AS;
END;
GO

USE [BarangayEServiceDB];
GO

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.objects
    WHERE schema_id = SCHEMA_ID(N'dbo')
      AND type IN ('U', 'V', 'SO')
      AND is_ms_shipped = 0
)
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;

        CREATE SEQUENCE [dbo].[CertificateReferenceSequence] AS int
            START WITH 1
            INCREMENT BY 1
            MINVALUE -2147483648
            MAXVALUE 2147483647
            NO CYCLE
            CACHE;

        CREATE SEQUENCE [dbo].[ComplaintReferenceSequence] AS int
            START WITH 1
            INCREMENT BY 1
            MINVALUE -2147483648
            MAXVALUE 2147483647
            NO CYCLE
            CACHE;

        CREATE SEQUENCE [dbo].[ReservationReferenceSequence] AS int
            START WITH 1
            INCREMENT BY 1
            MINVALUE -2147483648
            MAXVALUE 2147483647
            NO CYCLE
            CACHE;

        CREATE TABLE [dbo].[AllResidentRequests]
        (
            [ReferenceID] varchar(30) NOT NULL,
            [RequestType] varchar(100) NOT NULL,
            [DateSubmitted] datetime NOT NULL,
            [Status] varchar(30) NOT NULL,
            [IsArchived] bit NOT NULL CONSTRAINT [DF_AllResidentRequests_IsArchived] DEFAULT ((0)),
            [LastUpdated] datetime2(7) NULL,
            [IsAcknowledged] bit NOT NULL CONSTRAINT [DF__AllReside__IsAck__2AD55B43] DEFAULT ((1)),
            CONSTRAINT [PK__AllResid__E1A99A79ADD64B34] PRIMARY KEY CLUSTERED ([ReferenceID])
        );

        CREATE TABLE [dbo].[CertificateRequests]
        (
            [RequestID] int IDENTITY(1, 1) NOT NULL,
            [ResidentID] int NOT NULL,
            [CertificateType] nvarchar(100) NOT NULL,
            [DateRequested] datetime2(7) NOT NULL CONSTRAINT [DF__Certifica__DateR__6FE99F9F] DEFAULT (sysdatetime()),
            [Status] nvarchar(20) NOT NULL CONSTRAINT [DF__Certifica__Statu__70DDC3D8] DEFAULT ('Pending'),
            [Purpose] nvarchar(200) NULL,
            [AdditionalRemarks] nvarchar(1000) NULL,
            [ReferenceID] varchar(30) NULL,
            [CivilStatus] nvarchar(30) NULL,
            [Citizenship] nvarchar(100) NULL,
            [Occupation] nvarchar(100) NULL,
            [ResidencyStart] date NULL,
            [EmploymentStatus] nvarchar(100) NULL,
            [BusinessName] nvarchar(200) NULL,
            [BusinessAddress] nvarchar(255) NULL,
            [BusinessNature] nvarchar(100) NULL,
            [ApplicationType] nvarchar(30) NULL,
            [OwnershipType] nvarchar(100) NULL,
            [EducationalAttainment] nvarchar(100) NULL,
            [EligibilityConfirmed] bit NULL,
            CONSTRAINT [PK__Certific__33A8519A6A1537F9] PRIMARY KEY CLUSTERED ([RequestID])
        );

        CREATE TABLE [dbo].[CertificateSupportingDocuments]
        (
            [DocumentID] int IDENTITY(1, 1) NOT NULL,
            [RequestID] int NOT NULL,
            [FileName] nvarchar(255) NOT NULL,
            [FileData] varbinary(max) NOT NULL,
            [UploadedAt] datetime2(7) NOT NULL CONSTRAINT [DF__Certifica__Uploa__2334397B] DEFAULT (sysdatetime()),
            CONSTRAINT [PK__Certific__1ABEEF6F82771240] PRIMARY KEY CLUSTERED ([DocumentID])
        );

        CREATE TABLE [dbo].[Complaints]
        (
            [ComplaintID] int IDENTITY(1, 1) NOT NULL,
            [ResidentID] int NOT NULL,
            [Category] nvarchar(100) NOT NULL,
            [IncidentLocation] nvarchar(200) NOT NULL,
            [Description] nvarchar(1000) NOT NULL,
            [IncidentDate] datetime2(7) NOT NULL,
            [Status] nvarchar(40) NOT NULL CONSTRAINT [DF_Complaints_Status] DEFAULT (N'Pending'),
            [DateSubmitted] datetime2(7) NOT NULL CONSTRAINT [DF_Complaints_DateSubmitted] DEFAULT (sysdatetime()),
            [ReferenceID] varchar(30) NULL,
            CONSTRAINT [PK_Complaints] PRIMARY KEY CLUSTERED ([ComplaintID])
        );

        CREATE TABLE [dbo].[Equipment]
        (
            [EquipmentID] int IDENTITY(1, 1) NOT NULL,
            [EquipmentName] nvarchar(100) NOT NULL,
            [TotalQuantity] int NOT NULL CONSTRAINT [DF__Equipment__Total__02FC7413] DEFAULT ((0)),
            [AvailableQuantity] int NOT NULL CONSTRAINT [DF__Equipment__Avail__03F0984C] DEFAULT ((0)),
            [Description] nvarchar(255) NULL,
            CONSTRAINT [PK__Equipmen__34474599A702D823] PRIMARY KEY CLUSTERED ([EquipmentID])
        );

        CREATE TABLE [dbo].[EquipmentReservationItems]
        (
            [ReservationItemID] int IDENTITY(1, 1) NOT NULL,
            [ReservationID] int NOT NULL,
            [EquipmentID] int NOT NULL,
            [Quantity] int NOT NULL,
            CONSTRAINT [PK__Equipmen__4803A1DC3B948BFA] PRIMARY KEY CLUSTERED ([ReservationItemID]),
            CONSTRAINT [UQ__Equipmen__34AA2B5C8BB44545] UNIQUE NONCLUSTERED ([ReservationID], [EquipmentID]),
            CONSTRAINT [CK__Equipment__Quant__27F8EE98] CHECK ([Quantity]>(0))
        );

        CREATE TABLE [dbo].[EquipmentReservations]
        (
            [ReservationID] int IDENTITY(1, 1) NOT NULL,
            [ResidentID] int NOT NULL,
            [EventName] nvarchar(150) NOT NULL,
            [EventDate] date NOT NULL,
            [Purpose] nvarchar(255) NOT NULL,
            [DateRequested] datetime2(7) NOT NULL CONSTRAINT [DF__Equipment__DateR__07C12930] DEFAULT (sysdatetime()),
            [Status] nvarchar(20) NOT NULL CONSTRAINT [DF__Equipment__Statu__08B54D69] DEFAULT ('Pending'),
            [ReferenceID] varchar(30) NULL,
            [ReturnDate] date NULL,
            [ActualReturnDate] date NULL,
            [EventLocation] nvarchar(255) NOT NULL,
            [AdditionalRemarks] nvarchar(1000) NULL,
            CONSTRAINT [PK__Equipmen__B7EE5F043D41C318] PRIMARY KEY CLUSTERED ([ReservationID])
        );

        CREATE TABLE [dbo].[Residents]
        (
            [ResidentID] int IDENTITY(1, 1) NOT NULL,
            [FullName] varchar(100) NOT NULL,
            [Address] varchar(200) NULL,
            [ContactNumber] varchar(20) NOT NULL,
            [Email] varchar(50) NOT NULL,
            [PasswordHash] varchar(200) NOT NULL,
            [CreatedAt] datetime NULL CONSTRAINT [DF__Residents__Creat__5DCAEF64] DEFAULT (getdate()),
            [FirstName] varchar(50) NOT NULL CONSTRAINT [DF__Residents__First__14270015] DEFAULT (''),
            [LastName] varchar(50) NOT NULL CONSTRAINT [DF__Residents__LastN__151B244E] DEFAULT (''),
            [Suffix] varchar(10) NULL,
            [ProfilePicture] varbinary(max) NULL,
            [UserID] int NULL,
            [DateOfBirth] date NULL,
            [Purok] varchar(50) NULL,
            [CivilStatus] varchar(20) NULL,
            [Citizenship] varchar(50) NULL,
            [Occupation] varchar(100) NULL,
            [ResidencyStart] date NULL,
            [MiddleName] varchar(50) NULL,
            [Sex] varchar(10) NULL,
            [IsProfileComplete] bit NOT NULL CONSTRAINT [DF__Residents__IsPro__2057CCD0] DEFAULT ((0)),
            CONSTRAINT [PK__Resident__07FB00FCEF548279] PRIMARY KEY CLUSTERED ([ResidentID]),
            CONSTRAINT [UQ__Resident__536C85E4F525DF05] UNIQUE NONCLUSTERED ([Email])
        );

        CREATE TABLE [dbo].[Users]
        (
            [UserID] int NOT NULL,
            [LoginIdentifier] varchar(255) NOT NULL,
            [PasswordHash] varchar(255) NOT NULL,
            [Role] varchar(20) NOT NULL CONSTRAINT [DF__Users__Role__1C873BEC] DEFAULT ('resident'),
            [IsActive] bit NOT NULL CONSTRAINT [DF__Users__IsActive__1D7B6025] DEFAULT ((1)),
            [DeactivatedBy] varchar(10) NULL,
            CONSTRAINT [PK__Users__1788CCACFDDE19EA] PRIMARY KEY CLUSTERED ([UserID]),
            CONSTRAINT [UQ__Users__88EB24F7A6A0F08A] UNIQUE NONCLUSTERED ([LoginIdentifier]),
            CONSTRAINT [CK__Users__Role__1E6F845E] CHECK ([Role]='resident' OR [Role]='admin')
        );

        ALTER TABLE [dbo].[CertificateSupportingDocuments] WITH CHECK
            ADD CONSTRAINT [FK__Certifica__Reque__24285DB4] FOREIGN KEY ([RequestID])
            REFERENCES [dbo].[CertificateRequests] ([RequestID]);

        ALTER TABLE [dbo].[EquipmentReservationItems] WITH CHECK
            ADD CONSTRAINT [FK__Equipment__Equip__29E1370A] FOREIGN KEY ([EquipmentID])
            REFERENCES [dbo].[Equipment] ([EquipmentID]);

        ALTER TABLE [dbo].[EquipmentReservationItems] WITH CHECK
            ADD CONSTRAINT [FK__Equipment__Reser__28ED12D1] FOREIGN KEY ([ReservationID])
            REFERENCES [dbo].[EquipmentReservations] ([ReservationID]);

        ALTER TABLE [dbo].[Residents] WITH CHECK
            ADD CONSTRAINT [FK__Residents__UserI__1F63A897] FOREIGN KEY ([UserID])
            REFERENCES [dbo].[Users] ([UserID]);

        ALTER TABLE [dbo].[CertificateRequests] WITH CHECK
            ADD CONSTRAINT [FK_CertificateRequests_Residents] FOREIGN KEY ([ResidentID])
            REFERENCES [dbo].[Residents] ([ResidentID]);

        ALTER TABLE [dbo].[Complaints] WITH CHECK
            ADD CONSTRAINT [FK_Complaints_Residents] FOREIGN KEY ([ResidentID])
            REFERENCES [dbo].[Residents] ([ResidentID]);

        ALTER TABLE [dbo].[EquipmentReservations] WITH CHECK
            ADD CONSTRAINT [FK_EquipmentReservations_Residents] FOREIGN KEY ([ResidentID])
            REFERENCES [dbo].[Residents] ([ResidentID]);

        CREATE UNIQUE NONCLUSTERED INDEX [UX_CertificateRequests_ReferenceID]
            ON [dbo].[CertificateRequests] ([ReferenceID])
            WHERE ([ReferenceID] IS NOT NULL);

        CREATE UNIQUE NONCLUSTERED INDEX [UX_Complaints_ReferenceID]
            ON [dbo].[Complaints] ([ReferenceID])
            WHERE ([ReferenceID] IS NOT NULL);

        CREATE UNIQUE NONCLUSTERED INDEX [UX_EquipmentReservations_ReferenceID]
            ON [dbo].[EquipmentReservations] ([ReferenceID])
            WHERE ([ReferenceID] IS NOT NULL);

        COMMIT TRANSACTION;
        PRINT 'BarangayEServiceDB schema created.';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END
ELSE
BEGIN
    PRINT 'Existing database objects found. Schema creation skipped.';
END;

-- Optional first administrator for a local classroom installation.
DECLARE @DemoAdminUsername varchar(255) = 'admin';
DECLARE @DemoAdminPassword varchar(255) = 'admin123';

IF @DemoAdminUsername IS NOT NULL OR @DemoAdminPassword IS NOT NULL
BEGIN
    IF NULLIF(LTRIM(RTRIM(@DemoAdminUsername)), '') IS NULL
        OR NULLIF(LTRIM(RTRIM(@DemoAdminPassword)), '') IS NULL
        THROW 50001, 'Set both demo administrator values before running the script.', 1;

    IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
        THROW 50002, 'The Users table is missing. Run this setup against an empty database.', 1;

    SET @DemoAdminUsername = LTRIM(RTRIM(@DemoAdminUsername));

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @NextUserID int;
        SELECT @NextUserID = ISNULL(MAX(UserID), 0) + 1
        FROM dbo.Users WITH (TABLOCKX, HOLDLOCK);

        IF EXISTS (SELECT 1 FROM dbo.Users WHERE Role = 'admin')
        BEGIN
            PRINT 'An administrator already exists. Account creation skipped.';
        END
        ELSE
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.Users WHERE LoginIdentifier = @DemoAdminUsername)
                THROW 50003, 'This sign-in name is already in use.', 1;

            INSERT INTO dbo.Users (UserID, LoginIdentifier, PasswordHash, Role, IsActive)
            VALUES (@NextUserID, @DemoAdminUsername, @DemoAdminPassword, 'admin', 1);

            PRINT 'Local demo administrator created.';
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
