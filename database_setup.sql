-- Student Database Setup Script
-- Run this in SQL Server Management Studio

-- Create Database
CREATE DATABASE StudentDb;
GO

-- Use the database
USE StudentDb;
GO

-- Create Student Table
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(50) NOT NULL,
    DOB DATETIME NOT NULL,
    TotalMarks INT NOT NULL,
    CGPA FLOAT NOT NULL,
    Mobile VARCHAR(10) NOT NULL,
    [Address] VARCHAR(250) NULL,
    Email VARCHAR(50) NOT NULL,
    Course VARCHAR(10) NOT NULL,
    GraduationYear VARCHAR(4) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- Create an index on Email for faster lookups
CREATE UNIQUE INDEX IX_Students_Email ON Students(Email);
GO

-- Sample data (optional)
INSERT INTO Students (Name, DOB, TotalMarks, CGPA, Mobile, Address, Email, Course, GraduationYear)
VALUES 
    ('Siva', '2000-11-12 11:45:00', 452, 40.52, '9876543210', 'Chennai', 'siva@gmail.com', 'B.E', '2024'),
    ('Rama', '2001-05-20 14:30:00', 500, 68.7, '9876543211', 'Bangalore', 'rama@gmail.com', 'B.Tech', '2023'),
    ('John', '2002-08-15 09:00:00', 480, 75.5, '9876543212', 'Hyderabad', 'john@gmail.com', 'M.E', '2026');
GO

-- Verify the table
SELECT * FROM Students;
