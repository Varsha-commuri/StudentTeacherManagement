USE StudentTeacherDb;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.StudentRecords)
BEGIN
 INSERT INTO dbo.StudentRecords(StudentName, Course, Grade)
 VALUES (N'Aarav Sharma', N'Computer Science', N'A'),
        (N'Meera Iyer', N'Electronics', N'A-');
END;
GO
