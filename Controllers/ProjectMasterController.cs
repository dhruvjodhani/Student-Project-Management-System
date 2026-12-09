using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.ProjectMaster;
using MyBackend.Models;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectMasterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectMasterController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ProjectMaster/all
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllProjects()
        {
            try
            {
                var projects = await _context.ProjectMasters
                    .Select(x => new ProjectMasterReadDto
                    {
                        ProjectID = x.ProjectID,
                        ProjectTitle = x.ProjectTitle,
                        Description = x.Description
                    })
                    .ToListAsync();

                return Ok(new CommonResponse<List<ProjectMasterReadDto>>
                {
                    Success = true,
                    Data = projects,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<List<ProjectMasterReadDto>>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // GET: api/ProjectMaster/getById/1
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetProjectById(int id)
        {
            try
            {
                var project = await _context.ProjectMasters
                    .Where(x => x.ProjectID == id)
                    .Select(x => new ProjectMasterReadDto
                    {
                        ProjectID = x.ProjectID,
                        ProjectTitle = x.ProjectTitle,
                        Description = x.Description
                    })
                    .FirstOrDefaultAsync();

                if (project == null)
                {
                    return NotFound(new CommonResponse<ProjectMasterReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Project with Id {id} not found."
                    });
                }

                return Ok(new CommonResponse<ProjectMasterReadDto>
                {
                    Success = true,
                    Data = project,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<ProjectMasterReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // POST: api/ProjectMaster/add
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddProject(
            ProjectMasterCreateUpdateDto project)
        {
            if (project == null)
            {
                return BadRequest(new CommonResponse<ProjectMasterReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "Project data is required."
                });
            }

            try
            {
                var newProject = new ProjectMaster
                {
                    ProjectTitle = project.ProjectTitle,
                    Description = project.Description
                };

                await _context.ProjectMasters.AddAsync(newProject);
                await _context.SaveChangesAsync();

                var result = new ProjectMasterReadDto
                {
                    ProjectID = newProject.ProjectID,
                    ProjectTitle = newProject.ProjectTitle,
                    Description = newProject.Description
                };

                return CreatedAtAction(
                    nameof(GetProjectById),
                    new { id = newProject.ProjectID },
                    new CommonResponse<ProjectMasterReadDto>
                    {
                        Success = true,
                        Data = result,
                        Err = null
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<ProjectMasterReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // PUT: api/ProjectMaster/update/1
        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateProject(
            int id,
            ProjectMasterCreateUpdateDto project)
        {
            if (project == null)
            {
                return BadRequest(new CommonResponse<ProjectMasterReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "Project data is required."
                });
            }

            try
            {
                var oldProject =
                    await _context.ProjectMasters.FindAsync(id);

                if (oldProject == null)
                {
                    return NotFound(new CommonResponse<ProjectMasterReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Project with Id {id} not found."
                    });
                }

                oldProject.ProjectTitle = project.ProjectTitle;
                oldProject.Description = project.Description;

                await _context.SaveChangesAsync();

                var result = new ProjectMasterReadDto
                {
                    ProjectID = oldProject.ProjectID,
                    ProjectTitle = oldProject.ProjectTitle,
                    Description = oldProject.Description
                };

                return Ok(new CommonResponse<ProjectMasterReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<ProjectMasterReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // DELETE: api/ProjectMaster/delete/1
        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            try
            {
                var project =
                    await _context.ProjectMasters.FindAsync(id);

                if (project == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Project with Id {id} not found."
                    });
                }

                _context.ProjectMasters.Remove(project);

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