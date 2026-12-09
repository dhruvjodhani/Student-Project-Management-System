using Microsoft.EntityFrameworkCore;
using MyBackend.Configration;
using MyBackend.Configuration;
using MyBackend.Models;
using tk = MyBackend.Models.Task;
using ts = MyBackend.Models.TaskStatus;



namespace MyBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
            modelBuilder.ApplyConfiguration(new ProjectAllocationConfiguration());
            modelBuilder.ApplyConfiguration(new TaskConfiguration());

            base.OnModelCreating(modelBuilder);
        }


        public DbSet<UserType> UserTypes => Set<UserType>();

      
        public DbSet<User> Users => Set<User>();

        public DbSet<Role> Roles => Set<Role>();

        public DbSet<UserRole> UserRoles => Set<UserRole>();

        public DbSet<ProjectMaster> ProjectMasters => Set<ProjectMaster>();
        public DbSet<ProjectAllocation> ProjectAllocations => Set<ProjectAllocation>();

        public DbSet<tk> Tasks => Set<tk>();

        public DbSet<ts> TaskStatuses => Set<ts>();
         public DbSet<TaskPriority> TaskPriorities => Set<TaskPriority>();
    }
}