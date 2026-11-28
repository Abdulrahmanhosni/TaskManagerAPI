using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Exceptions;
using TaskManagerAPI.Extensions;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Returns all user tasks with filtering and pagination capabilities.
        /// </summary>
        /// <param name="title">Filter by title</param>
        /// <param name="priority">Filter by priority</param>
        /// <param name="pageNumber">Page number (1-100000)</param>
        /// <param name="pageSize">Number of items per page (1-50), default is 10</param>
        /// <returns>List of tasks with pagination metadata</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResult<TaskResponseDto>>> GetAllTasks(
             [MaxLength(100)] string? title,
             [MaxLength(20)] string? priority,
             [Range(1, 100000)] int pageNumber = 1,
             [Range(1, 50)] int pageSize = 10)
        {
            var userId = User.GetUserId();
            var tasks = await _taskService.GetAllTasksAsync(title, priority, pageNumber, pageSize, userId);

            return Ok(tasks);
        }

        /// <summary>
        /// Returns a specific task by its ID for the authenticated user.
        /// </summary>
        /// <param name="id">The task ID</param>
        /// <returns>The task details</returns>
        /// <remarks>
        /// Only returns tasks that belong to the authenticated user.
        /// Example request: GET /api/tasks/5
        /// </remarks>
        /// <exception cref="NotFoundException">Thrown when task is not found or doesn't belong to the user</exception>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskResponseDto>> GetTaskById(int id)
        {
            var userId = User.GetUserId();
            var task = await _taskService.GetTaskByIdAsync(id, userId);
            return Ok(task);
        }

        /// <summary>
        /// Creates a new task for the authenticated user.
        /// </summary>
        /// <param name="taskData">The task data to create</param>
        /// <returns>The created task details</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TaskResponseDto>> CreateTask([FromBody] CreateTaskDto taskData)
        {
            var userId = User.GetUserId();
            var newTask = await _taskService.CreateTaskAsync(taskData, userId);
            return CreatedAtAction(nameof(GetTaskById), new { id = newTask.Id }, newTask);
        }

        /// <summary>
        /// Updates a task for the authenticated user.
        /// </summary>
        /// <param name="id">The task ID</param>
        /// <param name="taskData">The updated task data</param>
        /// <returns>The updated task details</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<TaskResponseDto>> UpdateTask(int id, [FromBody] UpdateTaskDto taskData)
        {
            var userId = User.GetUserId();
            var updatedTask = await _taskService.UpdateTaskAsync(id, taskData, userId);

            return Ok(updatedTask);
        }

        /// <summary>
        /// Deletes a specific task by its ID for the authenticated user.
        /// </summary>
        /// <param name="id">The task ID to delete</param>
        /// <returns>No content on success</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = User.GetUserId();
            await _taskService.DeleteTaskAsync(id, userId);
            return NoContent();
        }
    }
}