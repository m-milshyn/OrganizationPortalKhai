using Microsoft.EntityFrameworkCore;
using OrganizationPortal.Api.Infrastructure;
using OrganizationPortal.Api.Models;

namespace OrganizationPortal.Api.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(OrganizationDbContext db, CancellationToken ct = default)
    {
        if (db.Database.IsRelational())
            await db.Database.MigrateAsync(ct);
        else
            await db.Database.EnsureCreatedAsync(ct);

        if (await db.Users.AnyAsync(ct))
            return;

        var positions = new[]
        {
            new Position { Id = 1, Title = "Розробник", Description = "Розробка ПЗ", MinSalary = 60000, MaxSalary = 120000, CreatedDate = new DateTime(2020, 1, 1), IsActive = true },
            new Position { Id = 2, Title = "Менеджер проектів", Description = "Управління проектами", MinSalary = 70000, MaxSalary = 130000, CreatedDate = new DateTime(2020, 1, 1), IsActive = true },
            new Position { Id = 3, Title = "HR-спеціаліст", Description = "Робота з персоналом", MinSalary = 50000, MaxSalary = 90000, CreatedDate = new DateTime(2020, 1, 1), IsActive = true },
            new Position { Id = 4, Title = "Менеджер з продажів", Description = "Продажі", MinSalary = 55000, MaxSalary = 110000, CreatedDate = new DateTime(2020, 1, 1), IsActive = true },
        };

        var departments = new[]
        {
            new Department { Id = 1, Name = "IT-відділ", Budget = 500000, CreatedDate = new DateTime(2020, 1, 15), IsActive = true, Description = "ІТ", Location = "Офіс 1, 3 поверх" },
            new Department { Id = 2, Name = "Відділ кадрів", Budget = 200000, CreatedDate = new DateTime(2019, 3, 10), IsActive = true, Description = "HR", Location = "Офіс 1, 2 поверх" },
            new Department { Id = 3, Name = "Відділ продажів", Budget = 800000, CreatedDate = new DateTime(2018, 6, 1), IsActive = true, Description = "Продажі", Location = "Офіс 1, 1 поверх" },
        };

        var employees = new[]
        {
            new Employee { Id = 1, FirstName = "Іван", LastName = "Петренко", Email = "ivan.petrenko@company.com", Salary = 75000, HireDate = new DateTime(2021, 5, 10), DepartmentId = 1, PositionId = 1, PhoneNumber = "+380-50-123-45-67" },
            new Employee { Id = 2, FirstName = "Марія", LastName = "Сидоренко", Email = "maria.sydorenko@company.com", Salary = 80000, HireDate = new DateTime(2020, 8, 15), DepartmentId = 1, PositionId = 1, PhoneNumber = "+380-67-234-56-78" },
            new Employee { Id = 3, FirstName = "Олексій", LastName = "Іваненко", Email = "oleksiy.ivanenko@company.com", Salary = 70000, HireDate = new DateTime(2022, 1, 20), DepartmentId = 1, PositionId = 2, PhoneNumber = "+380-63-345-67-89" },
            new Employee { Id = 4, FirstName = "Олена", LastName = "Козлова", Email = "olena.kozlova@company.com", Salary = 60000, HireDate = new DateTime(2021, 3, 5), DepartmentId = 2, PositionId = 3, PhoneNumber = "+380-50-456-78-90" },
            new Employee { Id = 5, FirstName = "Дмитро", LastName = "Смирнов", Email = "dmitro.smyrnov@company.com", Salary = 55000, HireDate = new DateTime(2022, 6, 12), DepartmentId = 2, PositionId = 3, PhoneNumber = "+380-67-567-89-01" },
            new Employee { Id = 6, FirstName = "Ольга", LastName = "Волкова", Email = "olha.volkova@company.com", Salary = 90000, HireDate = new DateTime(2019, 9, 1), DepartmentId = 3, PositionId = 4, PhoneNumber = "+380-63-678-90-12" },
        };

        var projects = new[]
        {
            new Project { Id = 1, Name = "Розробка веб-платформи", Description = "Нова веб-платформа", Budget = 500000, StartDate = new DateTime(2023, 1, 1), EndDate = new DateTime(2024, 6, 30), Status = "Активний", DepartmentId = 1, CreatedDate = new DateTime(2022, 12, 1) },
            new Project { Id = 2, Name = "Мобільний додаток", Description = "iOS/Android", Budget = 300000, StartDate = new DateTime(2023, 3, 1), EndDate = new DateTime(2024, 3, 31), Status = "Активний", DepartmentId = 1, CreatedDate = new DateTime(2023, 2, 1) },
            new Project { Id = 3, Name = "HR-система", Description = "Впровадження HR", Budget = 150000, StartDate = new DateTime(2023, 5, 1), EndDate = new DateTime(2023, 12, 31), Status = "В процесі", DepartmentId = 2, CreatedDate = new DateTime(2023, 4, 1) },
        };

        var tasks = new[]
        {
            new ProjectTask { Id = 1, Title = "Проектування архітектури", Description = "Архітектура веб-платформи", Priority = "Високий", Status = "Завершено", CreatedDate = new DateTime(2023, 1, 5), StartDate = new DateTime(2023, 1, 5), DueDate = new DateTime(2023, 2, 28), CompletedDate = new DateTime(2023, 2, 25), ProjectId = 1, AssignedEmployeeId = 3 },
            new ProjectTask { Id = 2, Title = "Розробка API", Description = "REST API", Priority = "Високий", Status = "В процесі", CreatedDate = new DateTime(2023, 3, 1), StartDate = new DateTime(2023, 3, 1), DueDate = new DateTime(2023, 5, 31), ProjectId = 1, AssignedEmployeeId = 1 },
            new ProjectTask { Id = 3, Title = "Розробка фронтенду", Description = "UI", Priority = "Середній", Status = "В процесі", CreatedDate = new DateTime(2023, 3, 15), StartDate = new DateTime(2023, 3, 15), DueDate = new DateTime(2023, 6, 30), ProjectId = 1, AssignedEmployeeId = 2 },
            new ProjectTask { Id = 4, Title = "Дизайн мобільного додатку", Description = "Дизайн", Priority = "Високий", Status = "Завершено", CreatedDate = new DateTime(2023, 3, 5), StartDate = new DateTime(2023, 3, 5), DueDate = new DateTime(2023, 4, 30), CompletedDate = new DateTime(2023, 4, 25), ProjectId = 2, AssignedEmployeeId = 2 },
            new ProjectTask { Id = 5, Title = "Аналіз вимог HR-системи", Description = "Вимоги", Priority = "Середній", Status = "В процесі", CreatedDate = new DateTime(2023, 5, 5), StartDate = new DateTime(2023, 5, 5), DueDate = new DateTime(2023, 6, 30), ProjectId = 3, AssignedEmployeeId = 4 },
        };

        db.Positions.AddRange(positions);
        db.Departments.AddRange(departments);
        db.Employees.AddRange(employees);
        db.Projects.AddRange(projects);
        db.Tasks.AddRange(tasks);

        db.Users.AddRange(
            new AppUser
            {
                Username = "admin",
                Email = "admin@organization.local",
                PasswordHash = PasswordHasher.Hash("Admin123!"),
                Role = UserRoles.Admin,
            },
            new AppUser
            {
                Username = "manager",
                Email = "manager@organization.local",
                PasswordHash = PasswordHasher.Hash("Manager123!"),
                Role = UserRoles.Manager,
                DepartmentId = 1,
            },
            new AppUser
            {
                Username = "employee",
                Email = "ivan.petrenko@company.com",
                PasswordHash = PasswordHasher.Hash("Employee123!"),
                Role = UserRoles.Employee,
                EmployeeId = 1,
            });

        await db.SaveChangesAsync(ct);
    }
}
