CREATE PROCEDURE  GetTodaysBirthdayStaffs1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TodayDay INT = DAY(GETDATE());
    DECLARE @TodayMonth INT = MONTH(GETDATE());

    SELECT 
        Name,
        [File]
    FROM StafsDetails
    WHERE 
        DOB IS NOT NULL
        AND IsDeleted = 0
        -- Check agar day aur month numeric hai
        AND ISNUMERIC(SUBSTRING(DOB, 1, 2)) = 1
        AND ISNUMERIC(SUBSTRING(DOB, 4, 2)) = 1
        -- Compare day aur month
        AND CAST(SUBSTRING(DOB, 1, 2) AS INT) = @TodayDay
        AND CAST(SUBSTRING(DOB, 4, 2) AS INT) = @TodayMonth
END

CREATE PROCEDURE GetTodaysBirthdayStudents1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TodayDay INT = DAY(GETDATE());
    DECLARE @TodayMonth INT = MONTH(GETDATE());

    SELECT 
        Name,
        ProfileAvatar,
        Class,
        Section
    FROM Students
    WHERE 
        DOB IS NOT NULL
        AND IsDeleted = 0
        -- Check agar day aur month numeric hai
        AND ISNUMERIC(SUBSTRING(DOB, 1, 2)) = 1
        AND ISNUMERIC(SUBSTRING(DOB, 4, 2)) = 1
        -- Compare day aur month
        AND CAST(SUBSTRING(DOB, 1, 2) AS INT) = @TodayDay
        AND CAST(SUBSTRING(DOB, 4, 2) AS INT) = @TodayMonth
END
CREATE TABLE tbl_CalendarEvents
(
    ID INT IDENTITY(1,1) PRIMARY KEY,   -- Auto-increment ID
    EventName NVARCHAR(255) NOT NULL,   -- Event ka naam
    EventDate DATE NOT NULL,            -- Sirf date
    EventTime TIME NOT NULL             -- Sirf time
);

CREATE TABLE tbl_Notice
(
    ID INT IDENTITY(1,1) PRIMARY KEY,   -- Auto-increment ID
    NoticeName NVARCHAR(255) NOT NULL,   -- Event ka naam
    NoticeDate DATE NOT NULL,            -- Sirf date
     CurrentDate DATE NOT NULL             -- Sirf time
);