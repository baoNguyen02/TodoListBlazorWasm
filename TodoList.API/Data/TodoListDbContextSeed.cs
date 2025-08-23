using Microsoft.AspNetCore.Identity;
using TodoList.API.Models;
using Task = System.Threading.Tasks.Task;
using TodoList.Models.Enums;

namespace TodoList.API.Data
{
    public class TodoListDbContextSeed
    {
        private readonly IPasswordHasher<User> _passwordHasher = new PasswordHasher<User>();
        public async Task SeedAsync(TodoListDbContext context, ILogger<TodoListDbContextSeed> logger)
        {
            if (!context.Users.Any())
            {
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    FistName = "Mr",
                    LastName = "admin",
                    Email = "admin@gmail.com",
                    UserName = "admin",
                };
                user.PasswordHash = _passwordHasher.HashPassword(user, "Admin@1234");
                context.Users.Add(user);
                await context.SaveChangesAsync();
            }

            if (!context.Tasks.Any())
            {
                var assignee = context.Users.FirstOrDefault();
                context.Tasks.Add(new Models.Task
                {
                    Id = Guid.NewGuid(),
                    Name = "Sample Task 1",
                    CreateDate = DateTime.UtcNow,
                    Priority = Priority.Medium,
                    Status = Status.Open,
                    AssigneeId = assignee?.Id,
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
