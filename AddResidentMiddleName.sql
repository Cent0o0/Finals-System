USE BarangayEServiceDB;
GO

IF COL_LENGTH('dbo.Residents', 'MiddleName') IS NULL
BEGIN
    ALTER TABLE dbo.Residents ADD MiddleName VARCHAR(50) NULL;
END;
