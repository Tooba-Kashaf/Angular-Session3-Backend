using System;
using System.Collections.Generic;
using TaskManager.Data;
using TaskManager.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TaskManager.DTOs;

namespace TaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController: ControllerBase
    {
        private readonly ITaskServices _taskServices;

        public TasksController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskResponseDTO>>> GetAllTasks()
        {
            var tasks = await _taskServices.GetAllTasksAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDTO>> GetTaskById([FromRoute] int id)
        {
            var result = await _taskServices.GetTaskByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequestDTO dto)
        {
            var created = await _taskServices.CreateTaskAsync(dto);
            return CreatedAtAction(nameof(GetTaskById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskRequestDTO updatedTask)
        {
            await _taskServices.UpdateTaskAsync(id, updatedTask);
            return NoContent();
        }

        [HttpPatch("{id}/toggle")]
        public async Task<IActionResult> ToggleTask([FromRoute] int id)
        {
            await _taskServices.ToggleTaskAsync(id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask([FromRoute] int id)
        {
            await _taskServices.DeleteTaskAsync(id);
            return NoContent();
        }
    }
}