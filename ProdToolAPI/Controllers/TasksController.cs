using Microsoft.AspNetCore.Mvc;
using ProductivityToolAppService;
using ProductivityToolAPI.DTOs;

namespace ProductivityToolAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ProdToolAppService _appService;

        public TasksController(ProdToolAppService appService)
        {
            _appService = appService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var tasks = _appService.GetAllTasks();
            var result = tasks.Select(t => new TaskResponseDto
            {
                Name = t.Name,
                Description = t.Description,
                Status = t.Status
            }).ToList();
            return Ok(result);
        }
        [HttpGet("{name}")]
        public IActionResult GetByName(string name)
        {
            var tasks = _appService.GetAllTasks();
            var task = tasks.FirstOrDefault(t =>
                t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (task == null)
                return NotFound(new { message = "Task not found." });
            return Ok(new TaskResponseDto
            {
                Name = task.Name,
                Description = task.Description,
                Status = task.Status
            });
        }
        [HttpPost]
        public IActionResult Create([FromBody] CreateTaskDto dto)
        {
            string result = _appService.AddTask(dto.Name, dto.Description);
            if (result != "Task added successfully.")
                return BadRequest(new { message = result });
            return CreatedAtAction(nameof(GetByName),
                new { name = dto.Name.ToUpper() },
                new { message = result });
        }

        [HttpPut("{name}")]
        public IActionResult Edit(string name, [FromBody] UpdateTaskDto dto)
        {
            string result = _appService.EditTask(name, dto.NewName, dto.NewDescription);
            if (result == "Task not found.")
                return NotFound(new { message = result });
            if (result != "Task updated successfully.")
                return BadRequest(new { message = result });
            return Ok(new { message = result });
        }
        [HttpPatch("{name}/status")]
        public IActionResult UpdateStatus(string name, [FromBody] UpdateStatusDto dto)
        {
            string result = _appService.UpdateTaskStatus(name, dto.Status);
            if (result == "Task not found.")
                return NotFound(new { message = result });
            if (result != "Task status updated successfully.")
                return BadRequest(new { message = result });
            return Ok(new { message = result });
        }

        [HttpDelete("{name}")]
        public IActionResult Delete(string name)
        {
            string result = _appService.DeleteTask(name);
            if (result == "Task not found.")
                return NotFound(new { message = result });
            return Ok(new { message = result });
        }
    }
}