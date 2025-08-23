using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoList.API.Repositories;
using TodoList.Models;
using TodoList.Models.Enums;

namespace TodoList.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;
        public TasksController(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetTaskList()
        {
            var tasks = await _taskRepository.GetTaskList();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(Guid id)
        {
            var task = await _taskRepository.GetById(id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(TaskCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest("Task cannot be null");
            }
            var createdTask = await _taskRepository.Create(new Models.Task()
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Priority = request.Priority,
                CreateDate = DateTime.Now,
                Status = Status.Open
            });
            return Ok(createdTask);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(Guid id, Models.Task task)
        {
            if (task == null || task.Id != id)
            {
                return BadRequest("Task ID mismatch or task is null");
            }
            var existingTask = await _taskRepository.GetById(id);
            if (existingTask == null)
            {
                return NotFound();
            }
            var updatedTask = await _taskRepository.Update(task);
            return Ok(updatedTask);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var task = await _taskRepository.GetById(id);
            if (task == null)
            {
                return NotFound();
            }
            await _taskRepository.Delete(task);
            return NoContent();
        }

    }
}
