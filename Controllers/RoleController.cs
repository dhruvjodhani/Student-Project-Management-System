using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.Role;
using MyBackend.Models;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class RoleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoleController(AppDbContext context)
        {
            _context = context;
        }

    
        [HttpGet("all")]
        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                var roles = await _context.Roles
                    .Select(x => new RoleReadDto
                    {
                        RoleId = x.RoleId,
                        RoleName = x.RoleName,
                        Description = x.Description
                    })
                    .ToListAsync();

                return Ok(new CommonResponse<List<RoleReadDto>>
                {
                    Success = true,
                    Data = roles,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<List<RoleReadDto>>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            try
            {
                var role = await _context.Roles
                    .Where(x => x.RoleId == id)
                    .Select(x => new RoleReadDto
                    {
                        RoleId = x.RoleId,
                        RoleName = x.RoleName,
                        Description = x.Description
                    })
                    .FirstOrDefaultAsync();

                if (role == null)
                {
                    return NotFound(new CommonResponse<RoleReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Role with Id {id} not found."
                    });
                }

                return Ok(new CommonResponse<RoleReadDto>
                {
                    Success = true,
                    Data = role,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<RoleReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

        
        [HttpPost("add")]
        public async Task<IActionResult> AddRole(RoleCreateUpdateDto role)
        {
            try
            {
               
                var newRole = new Role
                {
                    RoleName = role.RoleName,
                    Description = role.Description
                };

                await _context.Roles.AddAsync(newRole);
                await _context.SaveChangesAsync();

                var result = new RoleReadDto
                {
                    RoleId = newRole.RoleId,
                    RoleName = newRole.RoleName,
                    Description = newRole.Description
                };

                return CreatedAtAction(
                    nameof(GetRoleById),
                    new { id = newRole.RoleId },
                    new CommonResponse<RoleReadDto>
                    {
                        Success = true,
                        Data = result,
                        Err = null
                    });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<RoleReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

  
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateRole(
            int id,
            RoleCreateUpdateDto role)
        {
            try
            {
                

                var oldRole = await _context.Roles.FindAsync(id);

                if (oldRole == null)
                {
                    return NotFound(new CommonResponse<RoleReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Role with Id {id} not found."
                    });
                }

                oldRole.RoleName = role.RoleName;
                oldRole.Description = role.Description;

                await _context.SaveChangesAsync();

                var result = new RoleReadDto
                {
                    RoleId = oldRole.RoleId,
                    RoleName = oldRole.RoleName,
                    Description = oldRole.Description
                };

                return Ok(new CommonResponse<RoleReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<RoleReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

        // DELETE: api/Role/delete/1
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);

                if (role == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Role with Id {id} not found."
                    });
                }

                _context.Roles.Remove(role);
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