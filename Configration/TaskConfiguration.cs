using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBackend.Models;
using tk = MyBackend.Models.Task;

namespace MyBackend.Configuration
{
    public class TaskConfiguration : IEntityTypeConfiguration<tk>
    {
        public void Configure(EntityTypeBuilder<tk> builder)
        {
            builder.ToTable("Task");

            // Primary Key
            builder.HasKey(x => x.TaskID);

            // ProjectAllocation → Task
            builder.HasOne(x => x.ProjectAllocation)
                   .WithMany(x => x.Tasks)
                   .HasForeignKey(x => x.ProjectAllocationID)
                   .OnDelete(DeleteBehavior.Cascade);

            // TaskStatus → Task
            builder.HasOne(x => x.TaskStatus)
                   .WithMany(x => x.Tasks)
                   .HasForeignKey(x => x.TaskStatusID)
                   .OnDelete(DeleteBehavior.Restrict);

            // TaskPriority → Task
            builder.HasOne(x => x.TaskPriority)
                   .WithMany(x => x.Tasks)
                   .HasForeignKey(x => x.TaskPriorityID)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}