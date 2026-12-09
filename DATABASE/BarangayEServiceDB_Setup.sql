-- Barangay E-Service Management System
-- Fresh database installation only.

CREATE DATABASE BarangayEServiceDB;
GO

USE BarangayEServiceDB;
GO

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- COMPLAINT REFERENCE SEQUENCE

    CREATE SEQUENCE dbo.ComplaintReferenceSequence AS int
        START WITH 1 INCREMENT BY 1 NO CYCLE CACHE;

    -- USERS TABLE

    CREATE TABLE dbo.Users
    (
        UserID int NOT NULL PRIMARY KEY,
        LoginIdentifier varchar(255) NOT NULL,
        PasswordHash varchar(255) NOT NULL,
        Role varchar(20) NOT NULL DEFAULT ('resident'),
        IsActive bit NOT NULL DEFAULT (1),
        DeactivatedBy varchar(10) NULL,

        CONSTRAINT UQ_Users_LoginIdentifier
            UNIQUE (LoginIdentifier),

        CONSTRAINT CK_Users_Role
            CHECK (Role IN ('resident', 'admin'))
    );

    -- RESIDENTS TABLE

    CREATE TABLE dbo.Residents
    (
        ResidentID int IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        FullName varchar(100) NOT NULL,
        Address varchar(200) NULL,
        ContactNumber varchar(20) NOT NULL,
        CreatedAt datetime NULL DEFAULT (getdate()),
        FirstName varchar(50) NOT NULL DEFAULT (''),
        LastName varchar(50) NOT NULL DEFAULT (''),
        Suffix varchar(10) NULL,
        ProfilePicture varbinary(max) NULL,
        UserID int NULL,
        DateOfBirth date NULL,
        Purok varchar(50) NULL,
        MiddleName varchar(50) NULL,
        Sex varchar(10) NULL,
        IsProfileComplete bit NOT NULL DEFAULT (0),

        CONSTRAINT FK_Residents_Users
            FOREIGN KEY (UserID)
            REFERENCES dbo.Users (UserID)
    );

    -- CERTIFICATE REQUESTS TABLE

    CREATE TABLE dbo.CertificateRequests
    (
        RequestID int IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        ResidentID int NOT NULL,
        CertificateType nvarchar(100) NOT NULL,
        DateRequested datetime2(7) NOT NULL DEFAULT (sysdatetime()),
        Status nvarchar(20) NOT NULL DEFAULT ('Pending'),
        Purpose nvarchar(200) NULL,
        AdditionalRemarks nvarchar(1000) NULL,
        ReferenceID varchar(30) NULL,
        CivilStatus nvarchar(30) NULL,
        Citizenship nvarchar(100) NULL,
        Occupation nvarchar(100) NULL,
        ResidencyStart date NULL,
        EmploymentStatus nvarchar(100) NULL,
        BusinessName nvarchar(200) NULL,
        BusinessAddress nvarchar(255) NULL,
        BusinessNature nvarchar(100) NULL,
        ApplicationType nvarchar(30) NULL,
        OwnershipType nvarchar(100) NULL,
        EducationalAttainment nvarchar(100) NULL,
        EligibilityConfirmed bit NULL,
        PreparedAt datetime2 NULL,

        CONSTRAINT FK_CertificateRequests_Residents
            FOREIGN KEY (ResidentID)
            REFERENCES dbo.Residents (ResidentID)
    );

    -- CERTIFICATE SUPPORTING DOCUMENTS TABLE

    CREATE TABLE dbo.CertificateSupportingDocuments
    (
        DocumentID int IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        RequestID int NOT NULL,
        FileName nvarchar(255) NOT NULL,
        FileData varbinary(max) NOT NULL,
        UploadedAt datetime2(7) NOT NULL DEFAULT (sysdatetime()),

        CONSTRAINT FK_CertificateSupportingDocuments_CertificateRequests
            FOREIGN KEY (RequestID)
            REFERENCES dbo.CertificateRequests (RequestID)
    );

    -- EQUIPMENT TABLE

    CREATE TABLE dbo.Equipment
    (
        EquipmentID int IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        EquipmentName nvarchar(100) NOT NULL,
        TotalQuantity int NOT NULL DEFAULT (0),
        AvailableQuantity int NOT NULL DEFAULT (0),
        DamagedQuantity int NOT NULL CONSTRAINT DF_Equipment_DamagedQuantity DEFAULT (0),

        CONSTRAINT CK_Equipment_StockQuantities
            CHECK (AvailableQuantity >= 0 AND DamagedQuantity >= 0
                   AND CONVERT(bigint, AvailableQuantity) + DamagedQuantity <= TotalQuantity)
    );

    -- EQUIPMENT RESERVATIONS TABLE

    CREATE TABLE dbo.EquipmentReservations
    (
        ReservationID int IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        ResidentID int NOT NULL,
        EventName nvarchar(150) NOT NULL,
        EventDate date NOT NULL,
        Purpose nvarchar(255) NOT NULL,
        DateRequested datetime2(7) NOT NULL DEFAULT (sysdatetime()),
        Status nvarchar(20) NOT NULL DEFAULT ('Pending'),
        ReferenceID varchar(30) NULL,
        ReturnDate date NULL,
        ActualReturnDate date NULL,
        EventLocation nvarchar(255) NOT NULL,
        AdditionalRemarks nvarchar(1000) NULL,

        CONSTRAINT FK_EquipmentReservations_Residents
            FOREIGN KEY (ResidentID)
            REFERENCES dbo.Residents (ResidentID)
    );

    -- EQUIPMENT RESERVATION ITEMS TABLE

    CREATE TABLE dbo.EquipmentReservationItems
    (
        ReservationItemID int IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        ReservationID int NOT NULL,
        EquipmentID int NOT NULL,
        Quantity int NOT NULL,
        DamagedQuantity int NOT NULL CONSTRAINT DF_EquipmentReservationItems_DamagedQuantity DEFAULT (0),
        DamageRemarks nvarchar(500) NULL,

        CONSTRAINT UQ_EquipmentReservationItems_Reservation_Equipment
            UNIQUE (ReservationID, EquipmentID),

        CONSTRAINT CK_EquipmentReservationItems_Quantity
            CHECK (Quantity > 0),

        CONSTRAINT CK_EquipmentReservationItems_Damage
            CHECK (DamagedQuantity >= 0 AND DamagedQuantity <= Quantity
                   AND (DamagedQuantity = 0 OR NULLIF(LTRIM(RTRIM(DamageRemarks)), N'') IS NOT NULL)),

        CONSTRAINT FK_EquipmentReservationItems_Equipment
            FOREIGN KEY (EquipmentID)
            REFERENCES dbo.Equipment (EquipmentID),

        CONSTRAINT FK_EquipmentReservationItems_EquipmentReservations
            FOREIGN KEY (ReservationID)
            REFERENCES dbo.EquipmentReservations (ReservationID)
    );

    -- COMPLAINTS TABLE

    CREATE TABLE dbo.Complaints
    (
        ComplaintID int IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        ResidentID int NOT NULL,
        Category nvarchar(100) NOT NULL,
        IncidentLocation nvarchar(200) NOT NULL,
        Description nvarchar(1000) NOT NULL,
        IncidentDate datetime2(7) NOT NULL,
        Status nvarchar(40) NOT NULL DEFAULT (N'Pending'),
        DateSubmitted datetime2(7) NOT NULL DEFAULT (sysdatetime()),
        ReferenceID varchar(30) NULL,

        CONSTRAINT FK_Complaints_Residents
            FOREIGN KEY (ResidentID)
            REFERENCES dbo.Residents (ResidentID)
    );

    -- COMPLAINT EVIDENCE TABLE

    CREATE TABLE dbo.ComplaintEvidence
    (
        EvidenceID int IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        ComplaintID int NOT NULL,
        FileName nvarchar(255) NOT NULL,
        FileData varbinary(max) NOT NULL,
        UploadedAt datetime2(7) NOT NULL DEFAULT (sysdatetime()),

        CONSTRAINT FK_ComplaintEvidence_Complaints
            FOREIGN KEY (ComplaintID)
            REFERENCES dbo.Complaints (ComplaintID),

        CONSTRAINT CK_ComplaintEvidence_FileSize
            CHECK (DATALENGTH(FileData) BETWEEN 1 AND 5242880),

        INDEX IX_ComplaintEvidence_ComplaintID NONCLUSTERED (ComplaintID)
    );

    -- ALL RESIDENT REQUESTS TABLE

    CREATE TABLE dbo.AllResidentRequests
    (
        ReferenceID varchar(30) NOT NULL PRIMARY KEY,
        RequestType varchar(100) NOT NULL,
        DateSubmitted datetime NOT NULL,
        Status varchar(30) NOT NULL,
        IsArchived bit NOT NULL DEFAULT (0),
        LastUpdated datetime2(7) NULL,
        IsAcknowledged bit NOT NULL DEFAULT (1),
        RejectionReason nvarchar(500) NULL,
        CancellationReason nvarchar(500) NULL
    );

    -- UNIQUE REFERENCE NUMBERS

    CREATE UNIQUE INDEX UX_CertificateRequests_ReferenceID
        ON dbo.CertificateRequests (ReferenceID)
        WHERE ReferenceID IS NOT NULL;

    CREATE UNIQUE INDEX UX_Complaints_ReferenceID
        ON dbo.Complaints (ReferenceID)
        WHERE ReferenceID IS NOT NULL;

    CREATE UNIQUE INDEX UX_EquipmentReservations_ReferenceID
        ON dbo.EquipmentReservations (ReferenceID)
        WHERE ReferenceID IS NOT NULL;

CREATE TABLE dbo.ComplaintEvidence
(
    EvidenceID int IDENTITY(1,1) PRIMARY KEY,
    ComplaintID int NOT NULL,
    FileName nvarchar(255) NOT NULL,
    FileData varbinary(max) NOT NULL,
    UploadedAt datetime2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_ComplaintEvidence_Complaints
        FOREIGN KEY (ComplaintID)
        REFERENCES dbo.Complaints(ComplaintID)
);

ALTER TABLE dbo.AllResidentRequests
ADD CancellationReason nvarchar(500) NULL;

ALTER TABLE dbo.Equipment
ADD DamagedQuantity int NOT NULL DEFAULT (0);

ALTER TABLE dbo.EquipmentReservationItems
ADD DamagedQuantity int NOT NULL DEFAULT (0),
    DamageRemarks nvarchar(500) NULL;


    INSERT INTO dbo.Users
    (UserID, LoginIdentifier, PasswordHash, Role, IsActive, DeactivatedBy)
    VALUES
    (1, N'admin', N'Demo1234', N'admin', 1, NULL);

    COMMIT TRANSACTION;

    PRINT 'Database setup completed successfully.';

END TRY
BEGIN CATCH

    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO