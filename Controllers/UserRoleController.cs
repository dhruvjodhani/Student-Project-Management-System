using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.UserRole;
using MyBackend.Models;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserRoleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserRoleController(AppDbContext context)
        {
            _context = context;
        }


        // GET: api/UserRole/all
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.UserRoles
                    .Select(x => new UserRoleReadDto
                    {
                        UserId = x.UserId,
                        FullName = x.User.FullName,
                        RoleId = x.RoleId,
                        RoleName = x.Role.RoleName
                    })
                    .ToListAsync();

                return Ok(new CommonResponse<List<UserRoleReadDto>>
                {
                    Success = true,
                    Data = data,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<List<UserRoleReadDto>>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // GET: api/UserRole/getById/1
        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.UserRoles
                    .Where(x => x.RolePermissionId == id)
                    .Select(x => new UserRoleReadDto
                    {
                        UserId = x.UserId,
                        FullName = x.User.FullName,
                        RoleId = x.RoleId,
                        RoleName = x.Role.RoleName
                    })
                    .FirstOrDefaultAsync();

                if (data == null)
                {
                    return NotFound(new CommonResponse<UserRoleReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"UserRole with Id {id} not found."
                    });
                }

                return Ok(new CommonResponse<UserRoleReadDto>
                {
                    Success = true,
                    Data = data,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserRoleReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // POST: api/UserRole/add
        [HttpPost("add")]
        public async Task<IActionResult> Add(UserRoleCreateUpdateDto model)
        {
            if (model == null)
            {
                return BadRequest(new CommonResponse<UserRoleReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "UserRole data is required."
                });
            }

            try
            {
                // Check User exists
                var userExists = await _context.Users
                    .AnyAsync(x => x.UserId == model.UserId);

                if (!userExists)
                {
                    return BadRequest(new CommonResponse<UserRoleReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"User with Id {model.UserId} not found."
                    });
                }

                // Check Role exists
                var roleExists = await _context.Roles
                    .AnyAsync(x => x.RoleId == model.RoleId);

                if (!roleExists)
                {
                    return BadRequest(new CommonResponse<UserRoleReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Role with Id {model.RoleId} not found."
                    });
                }

                var newUserRole = new UserRole
                {
                    UserId = model.UserId,
                    RoleId = model.RoleId
                };

                await _context.UserRoles.AddAsync(newUserRole);
                await _context.SaveChangesAsync();

                var result = await _context.UserRoles
                    .Where(x => x.RolePermissionId == newUserRole.RolePermissionId)
                    .Select(x => new UserRoleReadDto
                    {
                        UserId = x.UserId,
                        FullName = x.User.FullName,
                        RoleId = x.RoleId,
                        RoleName = x.Role.RoleName
                    })
                    .FirstOrDefaultAsync();

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newUserRole.RolePermissionId },
                    new CommonResponse<UserRoleReadDto>
                    {
                        Success = true,
                        Data = result,
                        Err = null
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserRoleReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


        // PUT: api/UserRole/update/1
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(
            int id,
            UserRoleCreateUpdateDto model)
        {
            if (model == null)
            {
                return BadRequest(new CommonResponse<UserRoleReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "UserRole data is required."
                });
            }

            try
            {
                var data = await _context.UserRoles
                    .FindAsync(id);

                if (data == null)
                {
                    return NotFound(new CommonResponse<UserRoleReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"UserRole with Id {id} not found."
                    });
                }

                // Check User exists
                var userExists = await _context.Users
                    .AnyAsync(x => x.UserId == model.UserId);

                if (!userExists)
                {
                    return BadRequest(new CommonResponse<UserRoleReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"User with Id {model.UserId} not found."
                    });
                }

                // Check Role exists
                var roleExists = await _context.Roles
                    .AnyAsync(x => x.RoleId == model.RoleId);

                if (!roleExists)
                {
                    return BadRequest(new CommonResponse<UserRoleReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Role with Id {model.RoleId} not found."
                    });
                }

                data.UserId = model.UserId;
                data.RoleId = model.RoleId;

                await _context.SaveChangesAsync();

                var result = await _context.UserRoles
                    .Where(x => x.RolePermissionId == id)
                    .Select(x => new UserRoleReadDto
                    {
                        UserId = x.UserId,
                        FullName = x.User.FullName,
                        RoleId = x.RoleId,
                        RoleName = x.Role.RoleName
                    })
                    .FirstOrDefaultAsync();

                return Ok(new CommonResponse<UserRoleReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserRoleReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // DELETE: api/UserRole/delete/1
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var data = await _context.UserRoles
                    .FindAsync(id);

                if (data == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = $"UserRole with Id {id} not found."
                    });
                }

                _context.UserRoles.Remove(data);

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