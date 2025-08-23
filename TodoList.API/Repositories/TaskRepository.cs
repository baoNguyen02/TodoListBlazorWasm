using Microsoft.EntityFrameworkCore;
using TodoList.API.Models;
using TodoList.Models;
using Task = TodoList.API.Models.Task;

namespace TodoList.API.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TodoListDbContext _context;
        public TaskRepository(TodoListDbContext context)
        {
            _context = context;
        }

        public async Task<Task> Create(Task task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<Task> Delete(Task task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<Task> Update(Task task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<Task> GetById(Guid id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task<IEnumerable<TaskDTO>> GetTaskList()
        {
            return await _context.Tasks.Include(x => x.Assignee).Select(x => new TaskDTO()
            {
                Id = x.Id,
                Name = x.Name,
                AssigneeId = x.AssigneeId,
                CreateDate = x.CreateDate,
                Status = x.Status,
                Priority = x.Priority,
                AssigneeName = x.Assignee != null ? x.Assignee.FistName + ' ' + x.Assignee.LastName : null
            }).ToListAsync();
        }
    }
}
