using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static readonly string[] AllowedStatuses =
        {
            "Pending",
            "In Progress",
            "Done"
        };

        private static readonly string[] AllowedPriorities =
        {
            "Low",
            "Medium",
            "High"
        };

        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem
            {
                Id = 1,
                Title = "Study Angular",
                Description = "Review components and services",
                Status = "Pending",
                Priority = "High"
            },
            new TaskItem
            {
                Id = 2,
                Title = "Practice .NET API",
                Description = "Create simple API endpoints",
                Status = "In Progress",
                Priority = "Medium"
            }
        };

        [HttpGet]
        public ActionResult<List<TaskItem>> GetAllTasks(string? status, string? priority)
        {
            if (!string.IsNullOrWhiteSpace(status) && !IsValidStatus(status))
            {
                return BadRequest(new
                {
                    message = "Invalid status. Allowed values are: Pending, In Progress, Done."
                });
            }

            if (!string.IsNullOrWhiteSpace(priority) && !IsValidPriority(priority))
            {
                return BadRequest(new
                {
                    message = "Invalid priority. Allowed values are: Low, Medium, High."
                });
            }

            var result = tasks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                result = result.Where(t =>
                    t.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(priority))
            {
                result = result.Where(t =>
                    t.Priority.Equals(priority, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(result.ToList());
        }

[HttpGet("statistics")]
public ActionResult<TaskStatisticsDto> GetTaskStatistics()
{
    var statistics = new TaskStatisticsDto
    {
        TotalTasks = tasks.Count,

        PendingTasks = tasks.Count(t =>
            t.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)),

        InProgressTasks = tasks.Count(t =>
            t.Status.Equals("In Progress", StringComparison.OrdinalIgnoreCase)),

        DoneTasks = tasks.Count(t =>
            t.Status.Equals("Done", StringComparison.OrdinalIgnoreCase)),

        LowPriorityTasks = tasks.Count(t =>
            t.Priority.Equals("Low", StringComparison.OrdinalIgnoreCase)),

        MediumPriorityTasks = tasks.Count(t =>
            t.Priority.Equals("Medium", StringComparison.OrdinalIgnoreCase)),

        HighPriorityTasks = tasks.Count(t =>
            t.Priority.Equals("High", StringComparison.OrdinalIgnoreCase))
    };

    return Ok(statistics);
}

        [HttpGet("{id:int}")]
        public ActionResult<TaskItem> GetTaskById(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return NotFound(new
                {
                    message = $"Task with Id {id} was not found."
                });
            }

            return Ok(task);
        }

        [HttpPost]
        public ActionResult<TaskItem> CreateTask(CreateTaskDto newTaskDto)
        {
            var newId = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1;

            var newTask = new TaskItem
            {
                Id = newId,
                Title = newTaskDto.Title.Trim(),
                Description = newTaskDto.Description.Trim(),
                Status = newTaskDto.Status,
                Priority = newTaskDto.Priority,
                CreatedAt = DateTime.Now
            };

            tasks.Add(newTask);

            return CreatedAtAction(nameof(GetTaskById), new { id = newTask.Id }, newTask);
        }

        [HttpPut("{id}")]
        public ActionResult<TaskItem> UpdateTask(int id, UpdateTaskDto updatedTaskDto)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return NotFound(new
                {
                    message = $"Task with Id {id} was not found."
                });
            }

            task.Title = updatedTaskDto.Title.Trim();
            task.Description = updatedTaskDto.Description.Trim();
            task.Status = updatedTaskDto.Status;
            task.Priority = updatedTaskDto.Priority;

            return Ok(task);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return NotFound(new
                {
                    message = $"Task with Id {id} was not found."
                });
            }

            tasks.Remove(task);

            return Ok(new
            {
                message = $"Task with Id {id} was deleted successfully."
            });
        }

        private static bool IsValidStatus(string status)
        {
            return AllowedStatuses.Any(s =>
                s.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsValidPriority(string priority)
        {
            return AllowedPriorities.Any(p =>
                p.Equals(priority, StringComparison.OrdinalIgnoreCase));
        }
    }
}