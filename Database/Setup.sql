SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO
-- Run this entire script in SQL Server Management Studio or a SQL Server query window.
IF DB_ID('CampusEventsPhase2') IS NULL
    EXEC('CREATE DATABASE CampusEventsPhase2');
GO
USE CampusEventsPhase2;
GO
IF OBJECT_ID('dbo.Students', 'U') IS NULL
CREATE TABLE dbo.Students (
    StudentID VARCHAR(6) NOT NULL PRIMARY KEY CHECK (LEN(StudentID)=6 AND StudentID NOT LIKE '%[^0-9]%'),
    FullName NVARCHAR(100) NOT NULL CHECK (LEN(FullName) BETWEEN 3 AND 100),
    Email NVARCHAR(100) NOT NULL UNIQUE
);
GO
IF OBJECT_ID('dbo.Events', 'U') IS NULL
CREATE TABLE dbo.Events (
    EventID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL CHECK (LEN(Title) BETWEEN 3 AND 100),
    Category VARCHAR(20) NOT NULL CHECK (Category IN ('Workshop','Seminar','Sports','Social')),
    EventDate DATETIME2(0) NOT NULL,
    Venue NVARCHAR(100) NOT NULL CHECK (LEN(Venue)>0),
    Capacity INT NOT NULL CHECK (Capacity BETWEEN 1 AND 500)
);
GO
IF OBJECT_ID('dbo.Registrations', 'U') IS NULL
CREATE TABLE dbo.Registrations (
    RegistrationID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID VARCHAR(6) NOT NULL REFERENCES dbo.Students(StudentID),
    EventID INT NOT NULL REFERENCES dbo.Events(EventID) ON DELETE CASCADE,
    RegistrationDate DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_StudentEvent UNIQUE (StudentID, EventID)
);
GO
IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(40) NOT NULL UNIQUE,
    PasswordHash VARBINARY(32) NOT NULL,
    PasswordSalt VARBINARY(16) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Phone VARCHAR(15) NOT NULL CHECK (LEN(Phone) BETWEEN 8 AND 15 AND Phone NOT LIKE '%[^0-9]%'),
    Role VARCHAR(10) NOT NULL DEFAULT 'Student' CHECK (Role IN ('Student','Organizer')),
    StudentID VARCHAR(6) NULL REFERENCES dbo.Students(StudentID),
    CONSTRAINT CK_UserRole CHECK ((Role='Student' AND StudentID IS NOT NULL) OR (Role='Organizer' AND StudentID IS NULL))
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UQ_UserStudent' AND object_id=OBJECT_ID('dbo.Users'))
    CREATE UNIQUE INDEX UQ_UserStudent ON dbo.Users(StudentID) WHERE StudentID IS NOT NULL;
GO
CREATE OR ALTER VIEW dbo.EventSummary AS
SELECT e.EventID, e.Title, e.Category, e.EventDate, e.Venue, e.Capacity,
       COUNT(r.RegistrationID) AS RegisteredCount,
       e.Capacity - COUNT(r.RegistrationID) AS PlacesLeft
FROM dbo.Events e LEFT JOIN dbo.Registrations r ON e.EventID=r.EventID
GROUP BY e.EventID,e.Title,e.Category,e.EventDate,e.Venue,e.Capacity;
GO
-- Seed only once; re-running does not overwrite existing data.
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    INSERT dbo.Students(StudentID,FullName,Email) VALUES
      ('100001','Ahmed Al Harthy','student@example.com'),
      ('100002','Sara Al Balushi','student2@example.com'),
      ('100003','Maryam Al Lawati','maryam@example.com');
    INSERT dbo.Events(Title,Category,EventDate,Venue,Capacity) VALUES
      ('SQU Eats','Social',DATEADD(day,5,SYSDATETIME()),'Student Center',200),
      ('Meethaq','Seminar',DATEADD(day,7,SYSDATETIME()),'SQU Auditorium',150),
      ('CS Workshop','Workshop',DATEADD(day,9,SYSDATETIME()),'College of Science Lab 22S',3),
      ('Culture Day','Social',DATEADD(day,14,SYSDATETIME()),'By Science',300),
      ('Campus Football','Sports',DATEADD(day,16,SYSDATETIME()),'Sports Complex',22);
    INSERT dbo.Registrations(StudentID,EventID)
    SELECT s.StudentID,e.EventID FROM dbo.Students s CROSS JOIN dbo.Events e
    WHERE (e.Title='CS Workshop' AND s.StudentID IN ('100002','100003'))
       OR (e.Title='SQU Eats' AND s.StudentID='100001');
    INSERT dbo.Users(Username,PasswordHash,PasswordSalt,Email,Phone,Role,StudentID) VALUES
    ('organizer', 0x440c7043b1e7649c4affac718298a4dfe4c1e62ae075aa9144f8b2dbc93f665c, 0x60b1e16f360de0b98c97f19c08c607ca, 'organizer@example.com', '90000001', 'Organizer', NULL),
    ('student', 0x6821f6a64e9f8ece58ffe5d04b602612d631a9ddf8d07d9c6c64497df41520e4, 0x7ea1387ce4cde3777207d2d90201eb16, 'student@example.com', '90000002', 'Student', '100001'),
    ('student2', 0x6a55c188bdda8fead4c94f32d9244fb5d9f594608c6edf8570879aeb49bbd9e7, 0x10a6b13198e4cf1046750972cfad8975, 'student2@example.com', '90000003', 'Student', '100002'),
    ('student3', 0xed54cf940086c9a92f299765229896e5ae5eb07748ad0e1fb57d1f75c6fbdfb4, 0x9301a174b29e781bc7adcfe8512d2318, 'maryam@example.com', '90000004', 'Student', '100003');
    COMMIT;
END;
GO
SELECT * FROM dbo.EventSummary;
GO
