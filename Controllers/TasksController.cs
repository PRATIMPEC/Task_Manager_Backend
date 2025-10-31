using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static List<TaskItem> _tasks = new List<TaskItem>();
        private static int _nextId = 1;

        // GET: api/tasks
        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetTasks()
        {
            return Ok(_tasks.OrderByDescending(t => t.CreatedDate));
        }

        // GET: api/tasks/5
        [HttpGet("{id}")]
        public ActionResult<TaskItem> GetTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound(new { message = "Task not found" });
            }
            return Ok(task);
        }

        // POST: api/tasks
        [HttpPost]
        public ActionResult<TaskItem> CreateTask([FromBody] CreateTaskDto taskDto)
        {
            if (string.IsNullOrWhiteSpace(taskDto.Description))
            {
                return BadRequest(new { message = "Description is required" });
            }

            var task = new TaskItem
            {
                Id = _nextId++,
                Description = taskDto.Description,
                IsCompleted = false,
                CreatedDate = DateTime.UtcNow
            };

            _tasks.Add(task);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        // PUT: api/tasks/5
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, [FromBody] UpdateTaskDto taskDto)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound(new { message = "Task not found" });
            }

            if (taskDto.Description != null)
            {
                task.Description = taskDto.Description;
            }

            if (taskDto.IsCompleted.HasValue)
            {
                task.IsCompleted = taskDto.IsCompleted.Value;
            }

            return NoContent();
        }

        // DELETE: api/tasks/5
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound(new { message = "Task not found" });
            }

            _tasks.Remove(task);
            return NoContent();
        }
    }

    // DTOs
    public class CreateTaskDto
    {
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateTaskDto
    {
        public string? Description { get; set; }
        public bool? IsCompleted { get; set; }
    }
}