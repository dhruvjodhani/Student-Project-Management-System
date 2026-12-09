using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBackend.Models;


namespace MyBackend.Configration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("User");

            builder.HasKey(x => x.UserId);

            builder.Property(x => x.UserTypeID)
                   .IsRequired();


            builder.Property(x => x.FullName)
                   .IsRequired()
                   .HasMaxLength(150)
                   .HasColumnType("nvarchar(150)");

            //builder.Property(x => x.UserCode)
            //         .HasMaxLength(8)
                     //.HasColumnType("nvarchar(8)");

            builder.Property(x => x.Email)
                   .IsRequired()
                   .HasMaxLength(150)
                   .HasColumnType("nvarchar(150)");

            builder.HasIndex(x => x.Email).IsUnique();

            builder.Property(x => x.Password)
                   .IsRequired()
                   .HasColumnType("nvarchar(max)");

            builder.Property(x => x.MobileNumber)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnType("nvarchar(10)");

            builder.Property(x => x.ProfilePicturePath)
                    .IsRequired(false)
                    .HasMaxLength(500)
                    .HasColumnType("nvarchar(500)");

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.Property(x => x.IsDeleted);

            builder.HasOne(u => u.UserType)
                   .WithMany(u => u.Users)
                   .HasForeignKey(u => u.UserTypeID);
        }

    }
}
