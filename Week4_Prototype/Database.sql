IF DB_ID(N'StudentAttendanceDb') IS NULL
BEGIN
	CREATE DATABASE StudentAttendanceDb;
END;
GO

USE StudentAttendanceDb;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Students
	(
		StudentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
		FullName NVARCHAR(100) NOT NULL,
		Course NVARCHAR(100) NOT NULL,
		YearLevel INT NOT NULL CONSTRAINT CK_Students_YearLevel CHECK (YearLevel BETWEEN 1 AND 4)
	);
END;
GO
