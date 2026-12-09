using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.Task;
using MyBackend.Models;

using TaskModel = MyBackend.Models.Task;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public TaskController(AppDbContext context)
        {
            _context = context;
        }


        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet]
        public async Task<ActionResult<CommonResponse<object>>> GetAll(
        int pageNumber = 1,
        int pageSize = 10)
        {
            try
            {
               
                if (pageNumber < 1 || pageSize < 1)
                {
                    return BadRequest(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = "Page number and page size must be greater than 0."
                    });
                }

                
                var query = _context.Tasks
                    .AsNoTracking();

                
                var totalCount = await query.CountAsync();

                
                var tasks = await query
                    .OrderBy(x => x.TaskID)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new TaskReadDto
                    {
                        TaskID = x.TaskID,
                        ProjectAllocationID = x.ProjectAllocationID,

                        TaskStatusID = x.TaskStatusID,
                        TaskPriorityID = x.TaskPriorityID,

                        TaskTitle = x.TaskTitle,
                        TaskDescription = x.TaskDescription,

                        AssignedScore = x.AssignedScore,
                        EarnedScore = x.EarnedScore,
                        ProgressPercentage = x.ProgressPercentage,

                        TaskAssignedDate = x.TaskAssignedDate,
                        TaskStartDate = x.TaskStartDate,
                        TaskDueDate = x.TaskDueDate,
                        TaskCompletedDate = x.TaskCompletedDate,
                        NextFollowUpDate = x.NextFollowUpDate,

                        FacultyRemarks = x.FacultyRemarks,
                        StudentRemarks = x.StudentRemarks
                    })
                    .ToListAsync();

                
                var totalPages =
                    (int)Math.Ceiling(totalCount / (double)pageSize);

                return Ok(new CommonResponse<object>
                {
                    Success = true,
                    Data = new
                    {
                        items = tasks,
                        pageNumber = pageNumber,
                        pageSize = pageSize,
                        totalCount = totalCount,
                        totalPages = totalPages
                    },
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<object>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.Message ?? ex.Message
                });
            }
        }



        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{id}")]
        public async Task<ActionResult<CommonResponse<TaskReadDto>>> GetById(int id)
        {
            try
            {
                var task = await _context.Tasks
                    .AsNoTracking()
                    .Where(x => x.TaskID == id)
                    .Select(x => new TaskReadDto
                    {
                        TaskID = x.TaskID,
                        ProjectAllocationID = x.ProjectAllocationID,

                        TaskStatusID = x.TaskStatusID,
                        TaskPriorityID = x.TaskPriorityID,

                        TaskTitle = x.TaskTitle,
                        TaskDescription = x.TaskDescription,

                        AssignedScore = x.AssignedScore,
                        EarnedScore = x.EarnedScore,
                        ProgressPercentage = x.ProgressPercentage,

                        TaskAssignedDate = x.TaskAssignedDate,
                        TaskStartDate = x.TaskStartDate,
                        TaskDueDate = x.TaskDueDate,
                        TaskCompletedDate = x.TaskCompletedDate,
                        NextFollowUpDate = x.NextFollowUpDate,

                        FacultyRemarks = x.FacultyRemarks,
                        StudentRemarks = x.StudentRemarks
                    })
                    .FirstOrDefaultAsync();

                if (task == null)
                {
                    return NotFound(new CommonResponse<TaskReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Task not found."
                    });
                }

                return Ok(new CommonResponse<TaskReadDto>
                {
                    Success = true,
                    Data = task,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<TaskReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost]
        public async Task<ActionResult<CommonResponse<TaskReadDto>>> Create(
            TaskCreateUpdateDto dto)
        {
            try
            {
                
                var projectAllocationExists =
                    await _context.ProjectAllocations
                        .AnyAsync(x =>
                            x.ProjectAllocationID == dto.ProjectAllocationID);

                if (!projectAllocationExists)
                {
                    return BadRequest(new CommonResponse<TaskReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Project allocation does not exist."
                    });
                }


                var taskStatusExists =
                    await _context.TaskStatuses
                        .AnyAsync(x =>
                            x.TaskStatusID == dto.TaskStatusID);

                if (!taskStatusExists)
                {
                    return BadRequest(new CommonResponse<TaskReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Task status does not exist."
                    });
                }


                var taskPriorityExists =
                    await _context.TaskPriorities
                        .AnyAsync(x =>
                            x.TaskPriorityID == dto.TaskPriorityID);

                if (!taskPriorityExists)
                {
                    return BadRequest(new CommonResponse<TaskReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Task priority does not exist."
                    });
                }


              
                var task = new TaskModel
                {
                    ProjectAllocationID = dto.ProjectAllocationID,

                    TaskTitle = dto.TaskTitle,
                    TaskDescription = dto.TaskDescription,

                    TaskStatusID = dto.TaskStatusID,
                    TaskPriorityID = dto.TaskPriorityID,

                    AssignedScore = dto.AssignedScore,
                    EarnedScore = dto.EarnedScore,

                    ProgressPercentage = 0,

               
                    TaskAssignedDate = DateTime.Now,

                    TaskStartDate = dto.TaskStartDate,
                    TaskDueDate = dto.TaskDueDate,
                    TaskCompletedDate = dto.TaskCompletedDate,
                    NextFollowUpDate = dto.NextFollowUpDate,

                    FacultyRemarks = dto.FacultyRemarks,
                    StudentRemarks = dto.StudentRemarks
                };


                _context.Tasks.Add(task);

                await _context.SaveChangesAsync();


               
                var allocation = await _context.ProjectAllocations
                    .FirstOrDefaultAsync(x =>
                        x.ProjectAllocationID == dto.ProjectAllocationID);

                if (allocation != null)
                {
                    allocation.TotalTasksGiven += 1;

                    await _context.SaveChangesAsync();
                }


                var result = await _context.Tasks
                    .AsNoTracking()
                    .Where(x => x.TaskID == task.TaskID)
                    .Select(x => new TaskReadDto
                    {
                        TaskID = x.TaskID,
                        ProjectAllocationID = x.ProjectAllocationID,

                        TaskStatusID = x.TaskStatusID,
                        TaskPriorityID = x.TaskPriorityID,

                        TaskTitle = x.TaskTitle,
                        TaskDescription = x.TaskDescription,

                        AssignedScore = x.AssignedScore,
                        EarnedScore = x.EarnedScore,
                        ProgressPercentage = x.ProgressPercentage,

                        TaskAssignedDate = x.TaskAssignedDate,
                        TaskStartDate = x.TaskStartDate,
                        TaskDueDate = x.TaskDueDate,
                        TaskCompletedDate = x.TaskCompletedDate,
                        NextFollowUpDate = x.NextFollowUpDate,

                        FacultyRemarks = x.FacultyRemarks,
                        StudentRemarks = x.StudentRemarks
                    })
                    .FirstAsync();


                return Ok(new CommonResponse<TaskReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<TaskReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


  
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpPut("{id}")]
        public async Task<ActionResult<CommonResponse<TaskReadDto>>> Update(
            int id,
            TaskCreateUpdateDto dto)
        {
            try
            {
                var task = await _context.Tasks
                    .FirstOrDefaultAsync(x => x.TaskID == id);

                if (task == null)
                {
                    return NotFound(new CommonResponse<TaskReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Task not found."
                    });
                }


               
                var projectAllocationExists =
                    await _context.ProjectAllocations
                        .AnyAsync(x =>
                            x.ProjectAllocationID == dto.ProjectAllocationID);

                if (!projectAllocationExists)
                {
                    return BadRequest(new CommonResponse<TaskReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Project allocation does not exist."
                    });
                }


                
                var taskStatusExists =
                    await _context.TaskStatuses
                        .AnyAsync(x =>
                            x.TaskStatusID == dto.TaskStatusID);

                if (!taskStatusExists)
                {
                    return BadRequest(new CommonResponse<TaskReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Task status does not exist."
                    });
                }


                var taskPriorityExists =
                    await _context.TaskPriorities
                        .AnyAsync(x =>
                            x.TaskPriorityID == dto.TaskPriorityID);

                if (!taskPriorityExists)
                {
                    return BadRequest(new CommonResponse<TaskReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Task priority does not exist."
                    });
                }


           
                task.ProjectAllocationID = dto.ProjectAllocationID;

                task.TaskTitle = dto.TaskTitle;
                task.TaskDescription = dto.TaskDescription;

                task.TaskStatusID = dto.TaskStatusID;
                task.TaskPriorityID = dto.TaskPriorityID;

                task.AssignedScore = dto.AssignedScore;
                task.EarnedScore = dto.EarnedScore;

                task.TaskStartDate = dto.TaskStartDate;
                task.TaskDueDate = dto.TaskDueDate;
                task.TaskCompletedDate = dto.TaskCompletedDate;
                task.NextFollowUpDate = dto.NextFollowUpDate;

                task.FacultyRemarks = dto.FacultyRemarks;
                task.StudentRemarks = dto.StudentRemarks;


             
                if (dto.EarnedScore.HasValue &&
                    dto.AssignedScore > 0)
                {
                    task.ProgressPercentage =
                        (dto.EarnedScore.Value / dto.AssignedScore) * 100;

                    if (task.ProgressPercentage > 100)
                    {
                        task.ProgressPercentage = 100;
                    }
                }
                else
                {
                    task.ProgressPercentage = 0;
                }


                await _context.SaveChangesAsync();


             
                var result = await _context.Tasks
                    .AsNoTracking()
                    .Where(x => x.TaskID == id)
                    .Select(x => new TaskReadDto
                    {
                        TaskID = x.TaskID,
                        ProjectAllocationID = x.ProjectAllocationID,

                        TaskStatusID = x.TaskStatusID,
                        TaskPriorityID = x.TaskPriorityID,

                        TaskTitle = x.TaskTitle,
                        TaskDescription = x.TaskDescription,

                        AssignedScore = x.AssignedScore,
                        EarnedScore = x.EarnedScore,
                        ProgressPercentage = x.ProgressPercentage,

                        TaskAssignedDate = x.TaskAssignedDate,
                        TaskStartDate = x.TaskStartDate,
                        TaskDueDate = x.TaskDueDate,
                        TaskCompletedDate = x.TaskCompletedDate,
                        NextFollowUpDate = x.NextFollowUpDate,

                        FacultyRemarks = x.FacultyRemarks,
                        StudentRemarks = x.StudentRemarks
                    })
                    .FirstAsync();


                return Ok(new CommonResponse<TaskReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<TaskReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


      
        [Authorize(Roles = "Admin,Faculty")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<CommonResponse<object>>> Delete(int id)
        {
            try
            {
                var task = await _context.Tasks
                    .FirstOrDefaultAsync(x => x.TaskID == id);

                if (task == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = "Task not found."
                    });
                }


                var projectAllocationID = task.ProjectAllocationID;

                _context.Tasks.Remove(task);

                await _context.SaveChangesAsync();


              
                var allocation = await _context.ProjectAllocations
                    .FirstOrDefaultAsync(x =>
                        x.ProjectAllocationID == projectAllocationID);

                if (allocation != null &&
                    allocation.TotalTasksGiven > 0)
                {
                    allocation.TotalTasksGiven -= 1;

                    await _context.SaveChangesAsync();
                }


                return Ok(new CommonResponse<object>
                {
                    Success = true,
                    Data = null,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<object>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}