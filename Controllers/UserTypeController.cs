using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.UserType;
using MyBackend.Models;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserTypeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserTypeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/UserType/all
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.UserTypes
                    .Select(x => new UserTypeReadDto
                    {
                        UserTypeId = x.UserTypeID,
                        UserTypeName = x.UserTypeName,
                        Description = x.Description
                    })
                    .ToListAsync();

                return Ok(new CommonResponse<List<UserTypeReadDto>>
                {
                    Success = true,
                    Data = data,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<List<UserTypeReadDto>>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // GET: api/UserType/getById/1
        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.UserTypes
                    .Where(x => x.UserTypeID == id)
                    .Select(x => new UserTypeReadDto
                    {
                        UserTypeId = x.UserTypeID,
                        UserTypeName = x.UserTypeName,
                        Description = x.Description
                    })
                    .FirstOrDefaultAsync();

                if (data == null)
                {
                    return NotFound(new CommonResponse<UserTypeReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"UserType with Id {id} not found."
                    });
                }

                return Ok(new CommonResponse<UserTypeReadDto>
                {
                    Success = true,
                    Data = data,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserTypeReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // POST: api/UserType/add
        [HttpPost("add")]
        public async Task<IActionResult> Add(UserTypeCreateUpdateDto userType)
        {
            if (userType == null)
            {
                return BadRequest(new CommonResponse<UserTypeReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "UserType data is required."
                });
            }

            try
            {
                var newUserType = new UserType
                {
                    UserTypeName = userType.UserTypeName,
                    Description = userType.Description
                };

                await _context.UserTypes.AddAsync(newUserType);
                await _context.SaveChangesAsync();

                var result = new UserTypeReadDto
                {
                    UserTypeId = newUserType.UserTypeID,
                    UserTypeName = newUserType.UserTypeName,
                    Description = newUserType.Description
                };

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newUserType.UserTypeID },
                    new CommonResponse<UserTypeReadDto>
                    {
                        Success = true,
                        Data = result,
                        Err = null
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserTypeReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // PUT: api/UserType/update/1
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(
            int id,
            UserTypeCreateUpdateDto model)
        {
            if (model == null)
            {
                return BadRequest(new CommonResponse<UserTypeReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "UserType data is required."
                });
            }

            try
            {
                var data = await _context.UserTypes.FindAsync(id);

                if (data == null)
                {
                    return NotFound(new CommonResponse<UserTypeReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"UserType with Id {id} not found."
                    });
                }

                data.UserTypeName = model.UserTypeName;
                data.Description = model.Description;

                await _context.SaveChangesAsync();

                var result = new UserTypeReadDto
                {
                    UserTypeId = data.UserTypeID,
                    UserTypeName = data.UserTypeName,
                    Description = data.Description
                };

                return Ok(new CommonResponse<UserTypeReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserTypeReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        // DELETE: api/UserType/delete/1
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var data = await _context.UserTypes.FindAsync(id);

                if (data == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = $"UserType with Id {id} not found."
                    });
                }

                _context.UserTypes.Remove(data);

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