using Microsoft.EntityFrameworkCore;
using TodoApp.Data.Context;
using TodoApp.Data.Entities;

namespace TodoApp.Web.Services
{
    public class SeedDataService
    {
        private readonly TodoAppDbContext _context;
        private readonly IAuthService _authService;

        public SeedDataService(TodoAppDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task SeedAsync()
        {
            if (_context.Users.Any())
                return;

            var adminUser = await _authService.RegisterAsync(
                "کاربر ادمین",
                "admin",
                "admin@gmail.com",
                "admin123"
            );

            var regularUser = await _authService.RegisterAsync(
                "علی رضایی",
                "ali",
                "ali@gmail.com",
                "user123"
            );

            var managerUser = await _authService.RegisterAsync(
                "Jane Smith",
                "jane",
                "jane@todoapp.com",
                "manager123"
            );

            if (adminUser != null)
            {
                var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
                if (adminRole != null)
                {
                    var adminUserRole = new UserRole
                    {
                        UserId = adminUser.Id,
                        RoleId = adminRole.Id,
                        AssignedAt = DateTime.UtcNow
                    };
                    await _context.UserRoles.AddAsync(adminUserRole);
                }
            }

            if (managerUser != null)
            {
                var managerRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Manager");
                if (managerRole != null)
                {
                    var managerUserRole = new UserRole
                    {
                        UserId = managerUser.Id,
                        RoleId = managerRole.Id,
                        AssignedAt = DateTime.UtcNow
                    };
                    await _context.UserRoles.AddAsync(managerUserRole);
                }
            }

            if (regularUser != null)
            {
                var workCategory = await _context.TodoTaskCategories.FirstOrDefaultAsync(c => c.Title == "Work");
                var personalCategory = await _context.TodoTaskCategories.FirstOrDefaultAsync(c => c.Title == "Personal");

                var sampleTodos = new List<TodoTask>
                {
                    new TodoTask
                    {
                        Title = "Develop a web application",
                        Description = "develop and maintain the web app project",
                        UserId = regularUser.Id,
                        CategoryId = workCategory?.Id,
                        Priority = 3,
                        DueDate = DateTime.UtcNow.AddDays(3),
                        CreatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    new TodoTask
                    {
                        Title = "Debugging",
                        Description = "Debug project and make them work right",
                        UserId = regularUser.Id,
                        CategoryId = personalCategory?.Id,
                        Priority = 2,
                        DueDate = DateTime.UtcNow.AddDays(1),
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    },
                    new TodoTask
                    {
                        Title = "Testing",
                        Description = "Test the written code",
                        UserId = regularUser.Id,
                        CategoryId = workCategory?.Id,
                        Priority = 2,
                        CreatedAt = DateTime.UtcNow.AddDays(-3)
                    },
                    new TodoTask
                    {
                        Title = "Schedule dentist appointment",
                        Description = "Call dentist office to schedule routine cleaning",
                        UserId = regularUser.Id,
                        CategoryId = personalCategory?.Id,
                        Priority = 1,
                        CreatedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new TodoTask
                    {
                        Title = "Prepare presentation slides",
                        Description = "Create slides for the quarterly review meeting",
                        UserId = regularUser.Id,
                        CategoryId = workCategory?.Id,
                        Priority = 3,
                        DueDate = DateTime.UtcNow.AddDays(5),
                        IsComplete = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-7),
                        UpdatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                };

                await _context.TodoTasks.AddRangeAsync(sampleTodos);
            }

            await _context.SaveChangesAsync();
        }
    }
}
