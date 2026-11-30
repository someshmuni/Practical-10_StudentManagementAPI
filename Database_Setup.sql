IF DB_ID(N'StudentAPI') IS NULL
BEGIN
    CREATE DATABASE StudentAPI;
END
GO

USE StudentAPI;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name VARCHAR(100) NOT NULL,
        Email VARCHAR(100) NOT NULL,
        Course VARCHAR(100) NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (Name, Email, Course)
    VALUES
    ('Chithrashree', 'chit@gmail.com', 'CSE'),
    ('Lohitha Anushka', 'anu@gmail.com', 'CSE');
END
GO

SELECT * FROM dbo.Students;
GO
