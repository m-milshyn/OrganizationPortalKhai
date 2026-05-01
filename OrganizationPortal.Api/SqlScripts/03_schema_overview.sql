-- Огляд таблиць та кількості рядків (для звіту / перевірки після seed)

SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

SELECT 'Users' AS Tbl, COUNT(*) AS Cnt FROM Users
UNION ALL SELECT 'Departments', COUNT(*) FROM Departments
UNION ALL SELECT 'Positions', COUNT(*) FROM Positions
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Projects', COUNT(*) FROM Projects
UNION ALL SELECT 'Tasks', COUNT(*) FROM Tasks;
