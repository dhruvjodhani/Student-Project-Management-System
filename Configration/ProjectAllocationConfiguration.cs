using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBackend.Models;

namespace MyBackend.Configuration
{
    public class ProjectAllocationConfiguration : IEntityTypeConfiguration<ProjectAllocation>
    {
        public void Configure(EntityTypeBuilder<ProjectAllocation> builder)
        {
     

            builder.HasKey(x => x.ProjectAllocationID);

         
            builder.Property(x => x.ProjectID)
                   .IsRequired();

            builder.Property(x => x.StudentID)
                   .IsRequired();

         
            builder.Property(x => x.FacultyID)
                   .IsRequired();

          
            builder.Property(x => x.AssignedDate)
                   .IsRequired()
                   .HasDefaultValueSql("GETDATE()");

           
            builder.Property(x => x.ProjectStartDate)
                   .IsRequired();

            
            builder.Property(x => x.ProjectEndDate)
                   .IsRequired();

           
            builder.Property(x => x.TotalTasksGiven)
                   .IsRequired();

           
            builder.Property(x => x.TotalCompletedTasks)
                   .IsRequired();

            
            builder.Property(x => x.ProgressPercentage)
                   .HasColumnType("decimal(5,2)")
                   .IsRequired();

            
            builder.Property(x => x.OverAllGrade)
                   .HasMaxLength(1)
                   .IsRequired(false);



            // Project → ProjectAllocation
            builder.HasOne(x => x.Project)
                   .WithMany(x => x.ProjectAllocations)
                   .HasForeignKey(x => x.ProjectID)
                   .OnDelete(DeleteBehavior.Cascade);

            // Student → ProjectAllocation
            builder.HasOne(x => x.Student)
                   .WithMany(x => x.StudentProjectAllocations)
                   .HasForeignKey(x => x.StudentID)
                   .OnDelete(DeleteBehavior.NoAction);

            // Faculty → ProjectAllocation
            builder.HasOne(x => x.Faculty)
                   .WithMany(x => x.FacultyProjectAllocations)
                   .HasForeignKey(x => x.FacultyID)
                   .OnDelete(DeleteBehavior.NoAction);

        }
    }
}