using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.TaskStatus;
using MyBackend.Models;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskStatusController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskStatusController(AppDbContext context)
        {
            _context = context;
        }


        // GET: api/TaskStatus/all
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.TaskStatuses
                    .Select(x => new TaskStatusReadDto
                    {
                        TaskStatusID = x.TaskStatusID,
                        TaskStatusName = x.TaskStatusName,
                        TaskStatusCssClass = x.TaskStatusCssClass
                    })
                    .ToListAsync();

                return Ok(new CommonResponse<List<TaskStatusReadDto>>
                {
                    Success = true,
                    Data = data,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<List<TaskStatusReadDto>>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // GET: api/TaskStatus/getById/1
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.TaskStatuses
                    .Where(x => x.TaskStatusID == id)
                    .Select(x => new TaskStatusReadDto
                    {
                        TaskStatusID = x.TaskStatusID,
                        TaskStatusName = x.TaskStatusName,
                        TaskStatusCssClass = x.TaskStatusCssClass
                    })
                    .FirstOrDefaultAsync();

                if (data == null)
                {
                    return NotFound(new CommonResponse<TaskStatusReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"TaskStatus with Id {id} not found."
                    });
                }

                return Ok(new CommonResponse<TaskStatusReadDto>
                {
                    Success = true,
                    Data = data,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<TaskStatusReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // POST: api/TaskStatus/add
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> Add(TaskStatusCreateUpdateDto taskStatus)
        {
            if (taskStatus == null)
            {
                return BadRequest(new CommonResponse<TaskStatusReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "TaskStatus data is required."
                });
            }

            try
            {
                var newTaskStatus = new Models.TaskStatus
                {
                    TaskStatusName = taskStatus.TaskStatusName,
                    TaskStatusCssClass = taskStatus.TaskStatusCssClass
                };

                await _context.TaskStatuses.AddAsync(newTaskStatus);
                await _context.SaveChangesAsync();

                var result = new TaskStatusReadDto
                {
                    TaskStatusID = newTaskStatus.TaskStatusID,
                    TaskStatusName = newTaskStatus.TaskStatusName,
                    TaskStatusCssClass = newTaskStatus.TaskStatusCssClass
                };

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newTaskStatus.TaskStatusID },
                    new CommonResponse<TaskStatusReadDto>
                    {
                        Success = true,
                        Data = result,
                        Err = null
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<TaskStatusReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // PUT: api/TaskStatus/update/1
        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(
            int id,
            TaskStatusCreateUpdateDto taskStatus)
        {
            if (taskStatus == null)
            {
                return BadRequest(new CommonResponse<TaskStatusReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "TaskStatus data is required."
                });
            }

            try
            {
                var data = await _context.TaskStatuses.FindAsync(id);

                if (data == null)
                {
                    return NotFound(new CommonResponse<TaskStatusReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"TaskStatus with Id {id} not found."
                    });
                }

                data.TaskStatusName = taskStatus.TaskStatusName;
                data.TaskStatusCssClass = taskStatus.TaskStatusCssClass;

                await _context.SaveChangesAsync();

                var result = new TaskStatusReadDto
                {
                    TaskStatusID = data.TaskStatusID,
                    TaskStatusName = data.TaskStatusName,
                    TaskStatusCssClass = data.TaskStatusCssClass
                };

                return Ok(new CommonResponse<TaskStatusReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<TaskStatusReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // DELETE: api/TaskStatus/delete/1
        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var data = await _context.TaskStatuses.FindAsync(id);

                if (data == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = $"TaskStatus with Id {id} not found."
                    });
                }

                _context.TaskStatuses.Remove(data);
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