using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBackend.Data;

namespace MyBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }


        
        // Total Students
        

        [Authorize(Roles = "Admin")]
        [HttpGet("Query1")]
        public async Task<IActionResult> Query1()
        {
            var totalStudents = await _context.Users
                .CountAsync(x => x.UserType.UserTypeName == "Student");

            return Ok(new
            {
                totalStudents
            });
        }


        // Total Faculty
        
        [Authorize(Roles = "Admin")]
        [HttpGet("Query2")]
        public async Task<IActionResult> Query2()
        {
            var totalFaculty = await _context.Users
                .CountAsync(x => x.UserType.UserTypeName == "Faculty");

            return Ok(new
            {
                totalFaculty
            });
        }



        // Total Projects
       
        [Authorize(Roles = "Admin")]
        [HttpGet("Query3")]
        public async Task<IActionResult> Query3()
        {
            var totalProjects = await _context.ProjectMasters
                .CountAsync();

            return Ok(new
            {
                totalProjects
            });
        }


     
        // Total Tasks For Each Status

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query4")]
        public async Task<IActionResult> Query4()
        {
            var taskStatusCount = await _context.Tasks
                .GroupBy(t => t.TaskStatus.TaskStatusName)
                .Select(g => new
                {
                    Status = g.Key,
                    TotalTasks = g.Count()
                })
                .ToListAsync();

            return Ok(taskStatusCount);
        }


       
        // Task Count Priority Wise
        
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query5")]
        public async Task<IActionResult> Query5()
        {
            var taskCount = await _context.Tasks
                .GroupBy(t => t.TaskPriority.TaskPriorityName)
                .Select(g => new
                {
                    Priority = g.Key,
                    TotalTasks = g.Count()
                })
                .ToListAsync();

            return Ok(taskCount);
        }


       
        // Projects Assigned To Each Faculty
 

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("Query6")]
        public async Task<IActionResult> Query6()
        {
            var projectAssigned = await _context.ProjectAllocations
                .GroupBy(p => p.Faculty.FullName)
                .Select(g => new
                {
                    FacultyName = g.Key,
                    TotalProjects = g.Count()
                })
                .ToListAsync();

            return Ok(projectAssigned);
        }


        
        // Tasks Assigned To Each Student
   

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query7")]
        public async Task<IActionResult> Query7()
        {
            var taskAssigned = await _context.Tasks
                .GroupBy(t => t.ProjectAllocation.Student.FullName)
                .Select(g => new
                {
                    StudentName = g.Key,
                    TotalTasks = g.Count()
                })
                .ToListAsync();

            return Ok(taskAssigned);
        }


       
        // Top 10 Students Based On Average Score
      

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query8")]
        public async Task<IActionResult> Query8()
        {
            var topStudents = await _context.Tasks
                .Where(t => t.EarnedScore != null)
                .GroupBy(t => t.ProjectAllocation.Student.FullName)
                .Select(g => new
                {
                    StudentName = g.Key,
                    AverageScore = g.Average(t => t.EarnedScore)
                })
                .OrderByDescending(x => x.AverageScore)
                .Take(10)
                .ToListAsync();

            return Ok(topStudents);
        }


       
        // Bottom 10 Students Based On Average Score
        

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query9")]
        public async Task<IActionResult> Query9()
        {
            var result = await _context.Tasks
                .Where(t => t.EarnedScore != null)
                .GroupBy(t => t.ProjectAllocation.Student.FullName)
                .Select(g => new
                {
                    Student = g.Key,
                    TotalTasks = g.Count(),
                    AverageScore = g.Average(t => t.EarnedScore)
                })
                .OrderBy(x => x.AverageScore)
                .Take(10)
                .ToListAsync();

            var rankedResult = result
                .Select((x, index) => new
                {
                    Rank = index + 1,
                    Student = x.Student,
                    TotalTasks = x.TotalTasks,
                    AverageScore = Math.Round(
                        Convert.ToDecimal(x.AverageScore), 2)
                })
                .ToList();

            return Ok(rankedResult);
        }


        // Overdue Tasks
       

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("Query10")]
        public async Task<IActionResult> Query10()
        {
            var today = DateTime.Today;

            var result = await _context.Tasks
                .Where(x =>
                    x.TaskDueDate < today &&
                    x.TaskStatus.TaskStatusName != "Completed")
                .Select(x => new
                {
                    TaskID = x.TaskID,
                    TaskTitle = x.TaskTitle,
                    Student = x.ProjectAllocation.Student.FullName,
                    Faculty = x.ProjectAllocation.Faculty.FullName,
                    DueDate = x.TaskDueDate,

                    DaysOverdue = EF.Functions.DateDiffDay(
                        x.TaskDueDate,
                        today)
                })
                .OrderBy(x => x.DueDate)
                .ToListAsync();

            return Ok(result);
        }


    
        // Follow Up Tasks Within Next 7 Days
        

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("Query11")]
        public async Task<IActionResult> Query11()
        {
            var today = DateTime.Today;
            var next7Days = today.AddDays(7);

            var result = await _context.Tasks
                .Where(t =>
                    t.NextFollowUpDate >= today &&
                    t.NextFollowUpDate <= next7Days)
                .Select(t => new
                {
                    TaskTitle = t.TaskTitle,
                    Student = t.ProjectAllocation.Student.FullName,
                    Faculty = t.ProjectAllocation.Faculty.FullName,
                    FollowUpDate = t.NextFollowUpDate
                })
                .ToListAsync();

            return Ok(result);
        }


     
        // Students By Grade
      
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query12")]
        public async Task<IActionResult> Query12()
        {
            var result = await _context.ProjectAllocations
                .Where(a => a.OverAllGrade != null)
                .GroupBy(a => a.OverAllGrade)
                .Select(g => new
                {
                    Grade = g.Key,

                    Students = g
                        .Select(a => a.StudentID)
                        .Distinct()
                        .Count()
                })
                .OrderBy(g => g.Grade)
                .ToListAsync();

            return Ok(result);
        }


     
        // Month Wise Completed Tasks
        

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query13")]
        public async Task<IActionResult> Query13()
        {
            var result = await _context.Tasks
                .Where(x => x.TaskCompletedDate != null)
                .GroupBy(x => new
                {
                    Year = x.TaskCompletedDate.Value.Year,
                    Month = x.TaskCompletedDate.Value.Month
                })
                .OrderBy(x => x.Key.Year)
                .ThenBy(x => x.Key.Month)
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    CompletedTasks = g.Count()
                })
                .ToListAsync();

            return Ok(result);
        }


     
        // Role Wise Active User Count
       
        [Authorize(Roles = "Admin")]
        [HttpGet("Query14")]
        public async Task<IActionResult> Query14()
        {
            var result = await _context.UserRoles
                .Where(x => x.User.IsActive == true)
                .GroupBy(x => new
                {
                    x.Role.RoleId,
                    x.Role.RoleName
                })
                .Select(g => new
                {
                    RoleID = g.Key.RoleId,
                    Role = g.Key.RoleName,

                    ActiveUsers = g
                        .Select(x => x.UserId)
                        .Distinct()
                        .Count()
                })
                .OrderBy(x => x.Role)
                .ToListAsync();

            return Ok(result);
        }


        // Each Role With Assigned Users
        
        [Authorize(Roles = "Admin")]
        [HttpGet("Query15")]
        public async Task<IActionResult> Query15()
        {
            var result = await _context.UserRoles
                .Select(x => new
                {
                    Role = x.Role.RoleName,
                    UserName = x.User.FullName
                })
                .OrderBy(x => x.Role)
                .ThenBy(x => x.UserName)
                .ToListAsync();

            return Ok(result);
        }



        // Roles Having More Than 10 Users
       

        [Authorize(Roles = "Admin")]
        [HttpGet("Query16")]
        public async Task<IActionResult> Query16()
        {
            var result = await _context.UserRoles
                .GroupBy(x => new
                {
                    x.Role.RoleId,
                    x.Role.RoleName
                })
                .Where(g => g.Count() > 10)
                .Select(g => new
                {
                    Role = g.Key.RoleName,

                    TotalUsers = g
                        .Select(x => x.UserId)
                        .Distinct()
                        .Count()
                })
                .OrderByDescending(x => x.TotalUsers)
                .ToListAsync();

            return Ok(result);
        }


    
        // Role Statistics
       
        [Authorize(Roles = "Admin")]
        [HttpGet("Query17")]
        public async Task<IActionResult> Query17()
        {
            var roleStatistics = await _context.UserRoles
                .Join(
                    _context.Users,
                    ur => ur.UserId,
                    u => u.UserId,
                    (ur, u) => new
                    {
                        ur.RoleId,
                        u.IsActive
                    })
                .Join(
                    _context.Roles,
                    x => x.RoleId,
                    r => r.RoleId,
                    (x, r) => new
                    {
                        RoleName = r.RoleName,
                        x.IsActive
                    })
                .GroupBy(x => x.RoleName)
                .Select(g => new
                {
                    Role = g.Key,
                    TotalUsers = g.Count(),
                    ActiveUsers = g.Count(x => x.IsActive),
                    InactiveUsers = g.Count(x => !x.IsActive)
                })
                .ToListAsync();

            return Ok(roleStatistics);
        }


       
        // Tasks Due Within Next 7 Days
        

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query18")]
        public async Task<IActionResult> Query18()
        {
            var today = DateTime.Today;
            var next7Days = today.AddDays(7);

            var tasksDue = await _context.Tasks
                .Where(t =>
                    t.TaskDueDate != null &&
                    t.TaskDueDate >= today &&
                    t.TaskDueDate <= next7Days)
                .Join(
                    _context.ProjectAllocations,
                    t => t.ProjectAllocationID,
                    pa => pa.ProjectAllocationID,
                    (t, pa) => new
                    {
                        t.TaskID,
                        t.TaskTitle,
                        t.TaskDueDate,
                        pa.ProjectID,
                        pa.StudentID
                    })
                .Join(
                    _context.ProjectMasters,
                    x => x.ProjectID,
                    p => p.ProjectID,
                    (x, p) => new
                    {
                        x.TaskID,
                        x.TaskTitle,
                        x.TaskDueDate,
                        x.StudentID,
                        ProjectTitle = p.ProjectTitle
                    })
                .Join(
                    _context.Users,
                    x => x.StudentID,
                    u => u.UserId,
                    (x, u) => new
                    {
                        x.TaskID,
                        x.TaskTitle,
                        x.ProjectTitle,
                        Student = u.FullName,
                        x.TaskDueDate
                    })
                .OrderBy(x => x.TaskDueDate)
                .Select(x => new
                {
                    TaskID = x.TaskID,
                    TaskTitle = x.TaskTitle,
                    Project = x.ProjectTitle,
                    Student = x.Student,
                    DueDate = x.TaskDueDate,

                    DaysRemaining =
                        (x.TaskDueDate.Value.Date - today).Days
                })
                .ToListAsync();

            return Ok(tasksDue);
        }


     
        // Project Task Statistics
       

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query19")]
        public async Task<IActionResult> Query19()
        {
            var result = await _context.Tasks
                .GroupBy(x => new
                {
                    x.ProjectAllocation.ProjectID,
                    x.ProjectAllocation.Project.ProjectTitle
                })
                .Select(g => new
                {
                    Project = g.Key.ProjectTitle,

                    Tasks = g.Count(),

                    Completed = g.Count(x =>
                        x.TaskStatus.TaskStatusName == "Completed"),

                    Pending = g.Count(x =>
                        x.TaskStatus.TaskStatusName == "Pending"),

                    AvgProgress = Math.Round(
                        g.Average(x => x.ProgressPercentage), 2)
                })
                .OrderBy(x => x.Project)
                .ToListAsync();

            return Ok(result);
        }



        // Project Wise Score Statistics


        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query20")]
        public async Task<IActionResult> Query20()
        {
            var result = await _context.Tasks
                .GroupBy(x => new
                {
                    x.ProjectAllocation.ProjectID,
                    x.ProjectAllocation.Project.ProjectTitle
                })
                .Select(g => new
                {
                    Project = g.Key.ProjectTitle,

                    TotalAssignedScore =
                        g.Sum(x => x.AssignedScore),

                    TotalEarnedScore =
                        g.Sum(x => x.EarnedScore ?? 0),

                    ScorePercentage =
                        g.Sum(x => x.AssignedScore) == 0
                            ? 0
                            : Math.Round(
                                (
                                    g.Sum(x => x.EarnedScore ?? 0) /
                                    g.Sum(x => x.AssignedScore)
                                ) * 100,
                                2)
                })
                .OrderBy(x => x.Project)
                .ToListAsync();

            return Ok(result);
        }



        // Top 10 Projects Based On Average Score
    
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query21")]
        public async Task<IActionResult> Query21()
        {
            var result = await _context.Tasks
                .Where(x => x.EarnedScore != null)
                .GroupBy(x => new
                {
                    x.ProjectAllocation.ProjectID,
                    x.ProjectAllocation.Project.ProjectTitle
                })
                .Select(g => new
                {
                    Project = g.Key.ProjectTitle,

                    AverageScore =
                        g.Average(x => x.EarnedScore)
                })
                .OrderByDescending(x => x.AverageScore)
                .Take(10)
                .ToListAsync();

            var rankedResult = result
                .Select((x, index) => new
                {
                    Rank = index + 1,
                    x.Project,

                    AverageScore =
                        Math.Round(x.AverageScore ?? 0, 2)
                })
                .ToList();

            return Ok(rankedResult);
        }


      
        // Faculty Project And Task Statistics
        
        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("Query22")]
        public async Task<IActionResult> Query22()
        {
            var result = await _context.ProjectAllocations
                .GroupBy(x => new
                {
                    x.FacultyID,
                    x.Faculty.FullName
                })
                .Select(g => new
                {
                    Faculty = g.Key.FullName,

                    TotalProjects = g
                        .Select(x => x.ProjectID)
                        .Distinct()
                        .Count(),

                    TotalTasks = g
                        .SelectMany(x => x.Tasks)
                        .Count(),

                    AvgProgress = g
                        .SelectMany(x => x.Tasks)
                        .Any()
                            ? Math.Round(
                                g.SelectMany(x => x.Tasks)
                                 .Average(t => t.ProgressPercentage),
                                2)
                            : 0
                })
                .OrderByDescending(x => x.TotalProjects)
                .ToListAsync();

            return Ok(result);
        }


        // Student Completion Statistics
       
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query23")]
        public async Task<IActionResult> Query23()
        {
            var result = await _context.ProjectAllocations
                .GroupBy(x => new
                {
                    x.StudentID,
                    x.Student.FullName
                })
                .Select(g => new
                {
                    Student = g.Key.FullName,

                    TotalTasks = g
                        .SelectMany(x => x.Tasks)
                        .Count(),

                    CompletedTasks = g
                        .SelectMany(x => x.Tasks)
                        .Count(t =>
                            t.TaskStatus.TaskStatusName == "Completed"),

                    PendingTasks = g
                        .SelectMany(x => x.Tasks)
                        .Count(t =>
                            t.TaskStatus.TaskStatusName == "Pending"),

                    AvgScore =
                        g.SelectMany(x => x.Tasks)
                         .Where(t => t.EarnedScore != null)
                         .Any()
                            ? Math.Round(
                                g.SelectMany(x => x.Tasks)
                                 .Where(t => t.EarnedScore != null)
                                 .Average(t => t.EarnedScore.Value),
                                2)
                            : 0
                })
                .OrderBy(x => x.Student)
                .ToListAsync();

            return Ok(result);
        }


      
        // Overdue Projects
     

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("Query24")]
        public async Task<IActionResult> Query24()
        {
            var today = DateTime.Today;

            var result = await _context.ProjectAllocations
                .Where(x =>
                    x.ProjectEndDate < today &&
                    x.ProgressPercentage < 100)
                .Select(x => new
                {
                    Project = x.Project.ProjectTitle,
                    Student = x.Student.FullName,
                    Faculty = x.Faculty.FullName,
                    EndDate = x.ProjectEndDate,
                    Progress = x.ProgressPercentage
                })
                .OrderBy(x => x.EndDate)
                .ToListAsync();

            return Ok(result);
        }


        
        // Month Wise Completed Tasks
       

        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query25")]
        public async Task<IActionResult> Query25()
        {
            var result = await _context.Tasks
                .Where(x =>
                    x.TaskStatus.TaskStatusName == "Completed" &&
                    x.TaskCompletedDate != null)
                .GroupBy(x => new
                {
                    Year = x.TaskCompletedDate.Value.Year,
                    Month = x.TaskCompletedDate.Value.Month
                })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    CompletedTasks = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            return Ok(result);
        }


      
        // Faculty Ranking Based On Average Progress
       
        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("Query26")]
        public async Task<IActionResult> Query26()
        {
            var result = await _context.ProjectAllocations
                .GroupBy(x => new
                {
                    x.FacultyID,
                    x.Faculty.FullName
                })
                .Select(g => new
                {
                    Faculty = g.Key.FullName,

                    AvgProgress = Math.Round(
                        g.Average(x => x.ProgressPercentage),
                        2)
                })
                .OrderByDescending(x => x.AvgProgress)
                .ToListAsync();

            var rankedResult = result
                .Select((x, index) => new
                {
                    Rank = index + 1,
                    x.Faculty,
                    x.AvgProgress
                })
                .ToList();

            return Ok(rankedResult);
        }


      
        // Task Statistics For Every Project
       
        [Authorize(Roles = "Admin,Faculty,Student")]
        [HttpGet("Query27")]
        public async Task<IActionResult> Query27()
        {
            var today = DateTime.Today;

            var result = await _context.Tasks
                .GroupBy(x => new
                {
                    x.ProjectAllocation.ProjectID,
                    x.ProjectAllocation.Project.ProjectTitle
                })
                .Select(g => new
                {
                    Project = g.Key.ProjectTitle,

                    TotalTasks = g.Count(),

                    Completed = g.Count(x =>
                        x.TaskStatus.TaskStatusName == "Completed"),

                    Pending = g.Count(x =>
                        x.TaskStatus.TaskStatusName == "Pending"),

                    Overdue = g.Count(x =>
                        x.TaskDueDate != null &&
                        x.TaskDueDate.Value < today &&
                        x.TaskStatus.TaskStatusName != "Completed")
                })
                .OrderBy(x => x.Project)
                .ToListAsync();

            return Ok(result);
        }
    }
}


