-- Звіт: навантаження по відділах (кількість задач за статусами)
-- Використання: SSMS, база OrganizationPortalDb після застосування міграцій

DECLARE @deptId INT = NULL; -- обмежити один відділ, наприклад: SET @deptId = 1;

SELECT
    d.Id AS DepartmentId,
    d.Name AS DepartmentName,
    COUNT(t.Id) AS TotalTasks,
    COALESCE(SUM(CASE WHEN t.Status = N'Завершено' THEN 1 ELSE 0 END), 0) AS CompletedTasks,
    COALESCE(SUM(CASE WHEN t.Status = N'В процесі' THEN 1 ELSE 0 END), 0) AS InProgressTasks
FROM Departments d
LEFT JOIN Employees e ON e.DepartmentId = d.Id
LEFT JOIN Tasks t ON t.AssignedEmployeeId = e.Id
WHERE (@deptId IS NULL OR d.Id = @deptId)
GROUP BY d.Id, d.Name
ORDER BY d.Name;
