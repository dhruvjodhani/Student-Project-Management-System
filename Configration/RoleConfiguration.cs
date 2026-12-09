using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBackend.Models;

namespace MyBackend.Configration
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Role");

            builder.HasKey(x => x.RoleId);

            builder.Property(x => x.RoleName)
                   .IsRequired()
                   .HasMaxLength(50)
                   .HasColumnType("nvarchar(50)");

            builder.Property(x => x.Description)
                   .HasMaxLength(250)
                   .HasColumnType("nvarchar(250)");

            builder.HasData(
               new Role
               {
                   RoleId = 1,
                   RoleName = "Admin",
                   Description = "System Administrator"
               },
               new Role
               {
                   RoleId = 2,
                   RoleName = "Faculty",
                   Description = "Faculty Member"
               },
               new Role
               {
                   RoleId = 3,
                   RoleName = "Student",
                   Description = "Student"
               }
           );
        }
    }
}
