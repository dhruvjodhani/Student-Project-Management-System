using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;
using MyBackend.DTO.User;
using MyBackend.Models;
using MyBackend.Services;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IValidator<UserCreateUpdateDto> _validator;
        private readonly IFileService _fileService;

        public UserController(
            AppDbContext context,
            IValidator<UserCreateUpdateDto> validator,
            IFileService fileService)
        {
            _context = context;
            _validator = validator;
            _fileService = fileService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _context.Users
                    .Select(u => new UserReadDto
                    {
                        UserId = u.UserId,
                        UserTypeId = u.UserTypeID,
                        RoleId = u.UserRoles
                            .Select(ur => ur.RoleId)
                            .FirstOrDefault(),
                        RoleName = u.UserRoles
                            .Select(ur => ur.Role.RoleName)
                            .FirstOrDefault() ?? string.Empty,
                        FullName = u.FullName,
                        UserCode = u.UserCode,
                        Email = u.Email,
                        DepartmentName = u.DepartmentName,
                        Semester = u.Semester,
                        MobileNumber = u.MobileNumber,
                        ProfilePicturePath = u.ProfilePicturePath,
                        IsActive = u.IsActive,
                        IsDeleted = u.IsDeleted
                    })
                    .ToListAsync();

                return Ok(new CommonResponse<List<UserReadDto>>
                {
                    Success = true,
                    Data = users,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<List<UserReadDto>>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var user = await _context.Users
                    .Where(u => u.UserId == id)
                    .Select(u => new UserReadDto
                    {
                        UserId = u.UserId,
                        UserTypeId = u.UserTypeID,
                        RoleId = u.UserRoles
                            .Select(ur => ur.RoleId)
                            .FirstOrDefault(),
                        RoleName = u.UserRoles
                            .Select(ur => ur.Role.RoleName)
                            .FirstOrDefault() ?? string.Empty,
                        FullName = u.FullName,
                        UserCode = u.UserCode,
                        Email = u.Email,
                        DepartmentName = u.DepartmentName,
                        Semester = u.Semester,
                        MobileNumber = u.MobileNumber,
                        ProfilePicturePath = u.ProfilePicturePath,
                        IsActive = u.IsActive,
                        IsDeleted = u.IsDeleted
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return NotFound(new CommonResponse<UserReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"User with Id {id} not found."
                    });
                }

                return Ok(new CommonResponse<UserReadDto>
                {
                    Success = true,
                    Data = user,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        [HttpPost("add")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddUser([FromForm] UserCreateUpdateDto user)
        {
            
            if (user == null)
            {
                return BadRequest(new CommonResponse<UserReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "User data is required."
                });
            }

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(user);

            if (!validationResult.IsValid)
            {
                return BadRequest(new CommonResponse<object>
                {
                    Success = false,
                    Data = null,
                    Err = string.Join("; ", validationResult.Errors.Select(x => x.ErrorMessage))
                });
            }



            try
            {
                var userType = await _context.UserTypes
                    .FirstOrDefaultAsync(x => x.UserTypeID == user.UserTypeId);

                if (userType == null)
                {
                    return BadRequest(new CommonResponse<UserReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"UserType with Id {user.UserTypeId} not found."
                    });
                }

                var role = await _context.Roles
                    .FirstOrDefaultAsync(x => x.RoleId == user.RoleId);

                if (role == null)
                {
                    return BadRequest(new CommonResponse<UserReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Role with Id {user.RoleId} not found."
                    });
                }

                var profilePicturePath = user.ProfilePicturePath;

                if (user.ProfilePicture != null)
                {
                    profilePicturePath = await _fileService.UploadFileAsync(
                        user.ProfilePicture,
                        "Users");
                }

                var newUser = new User
                {
                    UserTypeID = user.UserTypeId,
                    FullName = user.FullName,
                    UserCode = user.UserCode,
                    Email = user.Email,
                    DepartmentName = user.DepartmentName,
                    Semester = user.Semester,
                    Password = user.Password,
                    MobileNumber = user.MobileNumber,
                    ProfilePicturePath = profilePicturePath,
                    IsActive = user.IsActive,
                    IsDeleted = user.IsDeleted
                };

                await _context.Users.AddAsync(newUser);
                await _context.SaveChangesAsync();

                await _context.UserRoles.AddAsync(new UserRole
                {
                    UserId = newUser.UserId,
                    RoleId = role.RoleId
                });
                await _context.SaveChangesAsync();

                var result = MapToReadDto(newUser, role);

                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = newUser.UserId },
                    new CommonResponse<UserReadDto>
                    {
                        Success = true,
                        Data = result,
                        Err = null
                    }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.InnerException?.InnerException?.Message
                         ?? ex.InnerException?.Message
                         ?? ex.Message
                });
            }
        }


        [HttpPut("update/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateUser(
            int id,
            [FromForm] UserCreateUpdateDto updatedUser)
        {
            if (updatedUser == null)
            {
                return BadRequest(new CommonResponse<UserReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = "User data is required."
                });
            }

            // FluentValidation
            var validationResult = await _validator.ValidateAsync(updatedUser);

            if (!validationResult.IsValid)
            {
                return BadRequest(new CommonResponse<object>
                {
                    Success = false,
                    Data = null,
                    Err = string.Join("; ", validationResult.Errors.Select(x => x.ErrorMessage))
                });
            }



            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.UserId == id);

                if (user == null)
                {
                    return NotFound(new CommonResponse<UserReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"User with Id {id} not found."
                    });
                }


                var userType = await _context.UserTypes
                    .FirstOrDefaultAsync(x => x.UserTypeID == updatedUser.UserTypeId);

                if (userType == null)
                {
                    return BadRequest(new CommonResponse<UserReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"UserType with Id {updatedUser.UserTypeId} not found."
                    });
                }

                var role = await _context.Roles
                    .FirstOrDefaultAsync(x => x.RoleId == updatedUser.RoleId);

                if (role == null)
                {
                    return BadRequest(new CommonResponse<UserReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"Role with Id {updatedUser.RoleId} not found."
                    });
                }

                if (updatedUser.ProfilePicture != null)
                {
                    _fileService.DeleteFile(user.ProfilePicturePath);

                    user.ProfilePicturePath = await _fileService.UploadFileAsync(
                        updatedUser.ProfilePicture,
                        "Users");
                }
                else
                {
                    user.ProfilePicturePath = updatedUser.ProfilePicturePath;
                }

                user.UserTypeID = updatedUser.UserTypeId;
                user.FullName = updatedUser.FullName;
                user.UserCode = updatedUser.UserCode;
                user.Email = updatedUser.Email;
                user.DepartmentName = updatedUser.DepartmentName;
                user.Semester = updatedUser.Semester;
                user.Password = updatedUser.Password;
                user.MobileNumber = updatedUser.MobileNumber;
                user.IsActive = updatedUser.IsActive;
                user.IsDeleted = updatedUser.IsDeleted;

                var existingUserRole = user.UserRoles.FirstOrDefault();

                if (existingUserRole != null)
                {
                    existingUserRole.RoleId = role.RoleId;
                }
                else
                {
                    user.UserRoles.Add(new UserRole
                    {
                        UserId = user.UserId,
                        RoleId = role.RoleId
                    });
                }

                await _context.SaveChangesAsync();

                var result = MapToReadDto(user, role);

                return Ok(new CommonResponse<UserReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);

                if (user == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        Data = null,
                        Err = $"User with Id {id} not found."
                    });
                }

                _fileService.DeleteFile(user.ProfilePicturePath);

                _context.Users.Remove(user);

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


        [HttpDelete("{id}/profile-picture")]
        public async Task<IActionResult> DeleteProfilePicture(int id)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.UserId == id);

                if (user == null)
                {
                    return NotFound(new CommonResponse<UserReadDto>
                    {
                        Success = false,
                        Data = null,
                        Err = $"User with Id {id} not found."
                    });
                }

                _fileService.DeleteFile(user.ProfilePicturePath);
                user.ProfilePicturePath = null;

                await _context.SaveChangesAsync();

                var role = user.UserRoles.Select(ur => ur.Role).FirstOrDefault();
                var result = MapToReadDto(user, role);

                return Ok(new CommonResponse<UserReadDto>
                {
                    Success = true,
                    Data = result,
                    Err = null
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonResponse<UserReadDto>
                {
                    Success = false,
                    Data = null,
                    Err = ex.Message
                });
            }
        }

        private static UserReadDto MapToReadDto(User user, Role? role)
        {
            return new UserReadDto
            {
                UserId = user.UserId,
                UserTypeId = user.UserTypeID,
                RoleId = role?.RoleId ?? 0,
                RoleName = role?.RoleName ?? string.Empty,
                FullName = user.FullName,
                UserCode = user.UserCode,
                Email = user.Email,
                DepartmentName = user.DepartmentName,
                Semester = user.Semester,
                MobileNumber = user.MobileNumber,
                ProfilePicturePath = user.ProfilePicturePath,
                IsActive = user.IsActive,
                IsDeleted = user.IsDeleted
            };
        }
    }
}
