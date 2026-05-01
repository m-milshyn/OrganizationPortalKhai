-- Пошук співробітників за фрагментом ПІБ або email та опційно відділом

DECLARE @q NVARCHAR(200) = N'іван'; -- фрагмент для пошуку
DECLARE @departmentId INT = NULL;  -- наприклад 1 для IT

SELECT
    e.Id,
    e.FirstName,
    e.LastName,
    e.Email,
    e.Salary,
    e.HireDate,
    d.Name AS DepartmentName,
    p.Title AS PositionTitle
FROM Employees e
LEFT JOIN Departments d ON d.Id = e.DepartmentId
LEFT JOIN Positions p ON p.Id = e.PositionId
WHERE
    (@departmentId IS NULL OR e.DepartmentId = @departmentId)
    AND (
        @q IS NULL OR @q = N''
        OR e.FirstName LIKE N'%' + @q + N'%'
        OR e.LastName LIKE N'%' + @q + N'%'
        OR e.Email LIKE N'%' + @q + N'%'
    )
ORDER BY e.LastName, e.FirstName;
