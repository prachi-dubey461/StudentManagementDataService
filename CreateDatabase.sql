-- Run this script in SQL Server Management Studio (SSMS).
IF DB_ID('StudentDB') IS NULL
    CREATE DATABASE StudentDB;
GO

USE StudentDB;
GO

IF OBJECT_ID('dbo.CourseHistory', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CourseHistory
    (
        HistoryId INT IDENTITY(1,1) PRIMARY KEY,
        StudentId INT NOT NULL,
        Course NVARCHAR(100) NOT NULL,
        ChangedAt DATETIME2 NOT NULL
    );
END
GO

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Course NVARCHAR(100) NOT NULL,
        Age INT NOT NULL CHECK (Age BETWEEN 1 AND 120)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (Name, Course, Age)
    VALUES
    ('Aarav', 'BSc IT', 20),
    ('Riya', 'BCA', 19),
    ('Kabir', 'BSc Computer Science', 21);
END
GO
