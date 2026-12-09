using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.ProjectAllocation;
using MyBackend.Models;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectAllocationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectAllocationController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ProjectAllocation
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet]
        public async Task<ActionResult<CommonResponse<List<ProjectAllocationReadDto>>>> GetAll()
        {
            try
            {
                var allocations = await _context.ProjectAllocations
                    .Include(x => x.Project)
                    .Include(x => x.Student)
                    .Include(x => x.Faculty)
                    .Select(x => new ProjectAllocationReadDto
                    {
                        ProjectAllocationID = x.ProjectAllocationID,

                        ProjectID = x.ProjectID,
                        ProjectTitle = x.Project != null
                            ? x.Project.ProjectTitle
                            : null,

                        StudentID = x.StudentID,
                        StudentName = x.Student != null
                            ? x.Student.FullName
                            : null,

                        FacultyID = x.FacultyID,
                        FacultyName = x.Faculty != null
                            ? x.Faculty.FullName
                            : null,

                        AssignedDate = x.AssignedDate,
                        ProjectStartDate = x.ProjectStartDate,
                        ProjectEndDate = x.ProjectEndDate,

                        TotalTasksGiven = x.TotalTasksGiven,
                        TotalCompletedTasks = x.TotalCompletedTasks,
                        ProgressPercentage = x.ProgressPercentage,
                        OverAllGrade = x.OverAllGrade
                    })
                    .ToListAsync();

                return Ok(new CommonResponse<List<ProjectAllocationReadDto>>
                {
                    Success = true,
                    Data = allocations,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<List<ProjectAllocationReadDto>>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // GET: api/ProjectAllocation/1
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("{id}")]
        public async Task<ActionResult<CommonResponse<ProjectAllocationReadDto>>> GetById(int id)
        {
            try
            {
                var allocation = await _context.ProjectAllocations
                    .Include(x => x.Project)
                    .Include(x => x.Student)
                    .Include(x => x.Faculty)
                    .Where(x => x.ProjectAllocationID == id)
                    .Select(x => new ProjectAllocationReadDto
                    {
                        ProjectAllocationID = x.ProjectAllocationID,

                        ProjectID = x.ProjectID,
                        ProjectTitle = x.Project != null
                            ? x.Project.ProjectTitle
                            : null,

                        StudentID = x.StudentID,
                        StudentName = x.Student != null
                            ? x.Student.FullName
                            : null,

                        FacultyID = x.FacultyID,
                        FacultyName = x.Faculty != null
                            ? x.Faculty.FullName
                            : null,

                        AssignedDate = x.AssignedDate,
                        ProjectStartDate = x.ProjectStartDate,
                        ProjectEndDate = x.ProjectEndDate,

                        TotalTasksGiven = x.TotalTasksGiven,
                        TotalCompletedTasks = x.TotalCompletedTasks,
                        ProgressPercentage = x.ProgressPercentage,
                        OverAllGrade = x.OverAllGrade
                    })
                    .FirstOrDefaultAsync();

                if (allocation == null)
                {
                    return NotFound(new CommonResponse<ProjectAllocationReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Project allocation not found."
                    });
                }

                return Ok(new CommonResponse<ProjectAllocationReadDto>
                {
                    Success = true,
                    Data = allocation,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<ProjectAllocationReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // POST: api/ProjectAllocation
        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost]
        public async Task<ActionResult<CommonResponse<ProjectAllocationReadDto>>> Create(
            ProjectAllocationCreateUpdateDto dto)
        {
            try
            {
                // Check Project
                var projectExists = await _context.ProjectMasters
                    .AnyAsync(x => x.ProjectID == dto.ProjectID);

                if (!projectExists)
                {
                    return BadRequest(new CommonResponse<ProjectAllocationReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Project does not exist."
                    });
                }

                // Check Student
                var studentExists = await _context.Users
                    .AnyAsync(x => x.UserId == dto.StudentID);

                if (!studentExists)
                {
                    return BadRequest(new CommonResponse<ProjectAllocationReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Student does not exist."
                    });
                }

                // Check Faculty
                var facultyExists = await _context.Users
                    .AnyAsync(x => x.UserId == dto.FacultyID);

                if (!facultyExists)
                {
                    return BadRequest(new CommonResponse<ProjectAllocationReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Faculty does not exist."
                    });
                }

                var allocation = new ProjectAllocation
                {
                    ProjectID = dto.ProjectID,
                    StudentID = dto.StudentID,
                    FacultyID = dto.FacultyID,

                    ProjectStartDate = dto.ProjectStartDate,
                    ProjectEndDate = dto.ProjectEndDate,

                    TotalTasksGiven = 0,
                    TotalCompletedTasks = 0,
                    ProgressPercentage = 0,

                    OverAllGrade = dto.OverAllGrade
                };

                _context.ProjectAllocations.Add(allocation);

                await _context.SaveChangesAsync();

                var result = await _context.ProjectAllocations
                    .Include(x => x.Project)
                    .Include(x => x.Student)
                    .Include(x => x.Faculty)
                    .Where(x => x.ProjectAllocationID == allocation.ProjectAllocationID)
                    .Select(x => new ProjectAllocationReadDto
                    {
                        ProjectAllocationID = x.ProjectAllocationID,

                        ProjectID = x.ProjectID,
                        ProjectTitle = x.Project != null
                            ? x.Project.ProjectTitle
                            : null,

                        StudentID = x.StudentID,
                        StudentName = x.Student != null
                            ? x.Student.FullName
                            : null,

                        FacultyID = x.FacultyID,
                        FacultyName = x.Faculty != null
                            ? x.Faculty.FullName
                            : null,

                        AssignedDate = x.AssignedDate,
                        ProjectStartDate = x.ProjectStartDate,
                        ProjectEndDate = x.ProjectEndDate,

                        TotalTasksGiven = x.TotalTasksGiven,
                        TotalCompletedTasks = x.TotalCompletedTasks,
                        ProgressPercentage = x.ProgressPercentage,

                        OverAllGrade = x.OverAllGrade
                    })
                    .FirstAsync();

                return Ok(new CommonResponse<ProjectAllocationReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<ProjectAllocationReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


      
        [Authorize(Roles = "Admin,Faculty")]
        [HttpPut("{id}")]
        public async Task<ActionResult<CommonResponse<ProjectAllocationReadDto>>> Update(
            int id,
            ProjectAllocationCreateUpdateDto dto)
        {
            try
            {
                var allocation = await _context.ProjectAllocations
                    .FirstOrDefaultAsync(x => x.ProjectAllocationID == id);

                if (allocation == null)
                {
                    return NotFound(new CommonResponse<ProjectAllocationReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = "Project allocation not found."
                    });
                }

                allocation.ProjectID = dto.ProjectID;
                allocation.StudentID = dto.StudentID;
                allocation.FacultyID = dto.FacultyID;

                allocation.ProjectStartDate = dto.ProjectStartDate;
                allocation.ProjectEndDate = dto.ProjectEndDate;

                allocation.OverAllGrade = dto.OverAllGrade;

                await _context.SaveChangesAsync();

                var result = await _context.ProjectAllocations
                    .Include(x => x.Project)
                    .Include(x => x.Student)
                    .Include(x => x.Faculty)
                    .Where(x => x.ProjectAllocationID == id)
                    .Select(x => new ProjectAllocationReadDto
                    {
                        ProjectAllocationID = x.ProjectAllocationID,

                        ProjectID = x.ProjectID,
                        ProjectTitle = x.Project != null
                            ? x.Project.ProjectTitle
                            : null,

                        StudentID = x.StudentID,
                        StudentName = x.Student != null
                            ? x.Student.FullName
                            : null,

                        FacultyID = x.FacultyID,
                        FacultyName = x.Faculty != null
                            ? x.Faculty.FullName
                            : null,

                        AssignedDate = x.AssignedDate,
                        ProjectStartDate = x.ProjectStartDate,
                        ProjectEndDate = x.ProjectEndDate,

                        TotalTasksGiven = x.TotalTasksGiven,
                        TotalCompletedTasks = x.TotalCompletedTasks,
                        ProgressPercentage = x.ProgressPercentage,

                        OverAllGrade = x.OverAllGrade
                    })
                    .FirstAsync();

                return Ok(new CommonResponse<ProjectAllocationReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CommonResponse<ProjectAllocationReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


        // DELETE: api/ProjectAllocation/1
        [Authorize(Roles = "Admin,Faculty")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<CommonResponse<object>>> Delete(int id)
        {
            try
            {
                var allocation = await _context.ProjectAllocations
                    .FirstOrDefaultAsync(x => x.ProjectAllocationID == id);

                if (allocation == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = "Project allocation not found."
                    });
                }

                _context.ProjectAllocations.Remove(allocation);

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