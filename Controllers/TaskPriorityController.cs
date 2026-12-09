using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.TaskPriority;
using MyBackend.Models;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskPriorityController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskPriorityController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/TaskPriority/all
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllTaskPriorities()
        {
            try
            {
                var taskPriorities = await _context.TaskPriorities
                    .Select(x => new TaskPriorityReadDto
                    {
                        TaskPriorityID = x.TaskPriorityID,
                        TaskPriorityName = x.TaskPriorityName,
                        TaskPriorityCssClass = x.TaskPriortyCssClass
                    })
                    .ToListAsync();

                return Ok(new CommonResponse<List<TaskPriorityReadDto>>
                {
                    Success = true,
                    Data = taskPriorities,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<List<TaskPriorityReadDto>>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

        // GET: api/TaskPriority/getById/1
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetTaskPriorityById(int id)
        {
            try
            {
                var taskPriority = await _context.TaskPriorities
                    .Where(x => x.TaskPriorityID == id)
                    .Select(x => new TaskPriorityReadDto
                    {
                        TaskPriorityID = x.TaskPriorityID,
                        TaskPriorityName = x.TaskPriorityName,
                        TaskPriorityCssClass = x.TaskPriortyCssClass
                    })
                    .FirstOrDefaultAsync();

                if (taskPriority == null)
                {
                    return NotFound(new CommonResponse<TaskPriorityReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Task Priority with Id {id} not found."
                    });
                }

                return Ok(new CommonResponse<TaskPriorityReadDto>
                {
                    Success = true,
                    Data = taskPriority,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<TaskPriorityReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

        // POST: api/TaskPriority/add
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddTaskPriority(
            TaskPriorityCreateUpdateDto taskPriority)
        {
            if (taskPriority == null)
            {
                return BadRequest(new CommonResponse<TaskPriorityReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "Task Priority data is required."
                });
            }

            try
            {
                var newTaskPriority = new TaskPriority
                {
                    TaskPriorityName = taskPriority.TaskPriorityName,
                    TaskPriortyCssClass = taskPriority.TaskPriorityCssClass
                };

                await _context.TaskPriorities.AddAsync(newTaskPriority);
                await _context.SaveChangesAsync();

                var result = new TaskPriorityReadDto
                {
                    TaskPriorityID = newTaskPriority.TaskPriorityID,
                    TaskPriorityName = newTaskPriority.TaskPriorityName,
                    TaskPriorityCssClass = newTaskPriority.TaskPriortyCssClass
                };

                return CreatedAtAction(
                    nameof(GetTaskPriorityById),
                    new { id = newTaskPriority.TaskPriorityID },
                    new CommonResponse<TaskPriorityReadDto>
                    {
                        Success = true,
                        Data = result,
                        Err = null
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<TaskPriorityReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

        // PUT: api/TaskPriority/update/1
        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateTaskPriority(
            int id,
            TaskPriorityCreateUpdateDto taskPriority)
        {
            if (taskPriority == null)
            {
                return BadRequest(new CommonResponse<TaskPriorityReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "Task Priority data is required."
                });
            }

            try
            {
                var oldTaskPriority =
                    await _context.TaskPriorities.FindAsync(id);

                if (oldTaskPriority == null)
                {
                    return NotFound(new CommonResponse<TaskPriorityReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Task Priority with Id {id} not found."
                    });
                }

                oldTaskPriority.TaskPriorityName =
                    taskPriority.TaskPriorityName;

                oldTaskPriority.TaskPriortyCssClass =
                    taskPriority.TaskPriorityCssClass;

                await _context.SaveChangesAsync();

                var result = new TaskPriorityReadDto
                {
                    TaskPriorityID = oldTaskPriority.TaskPriorityID,
                    TaskPriorityName = oldTaskPriority.TaskPriorityName,
                    TaskPriorityCssClass =
                        oldTaskPriority.TaskPriortyCssClass
                };

                return Ok(new CommonResponse<TaskPriorityReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<TaskPriorityReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

        // DELETE: api/TaskPriority/delete/1
        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteTaskPriority(int id)
        {
            try
            {
                var taskPriority =
                    await _context.TaskPriorities.FindAsync(id);

                if (taskPriority == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Task Priority with Id {id} not found."
                    });
                }

                _context.TaskPriorities.Remove(taskPriority);

                await _context.SaveChangesAsync();

                return Ok(new CommonResponse<object>
                {
                    Success = true,
                    Data = null,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<object>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }
    }
}