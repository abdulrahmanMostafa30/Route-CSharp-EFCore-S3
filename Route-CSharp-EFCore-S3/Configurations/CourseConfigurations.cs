using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route_CSharp_EFCore_S3.Models;

namespace Route_CSharp_EFCore_S3.Configurations
{
    public class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");

            builder.HasKey(c => c.Crs_Id);

            builder.Property(c => c.Crs_Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Duration)
                   .IsRequired();

            // Relations
            builder.HasOne(c => c.Topic)
                   .WithMany(t => t.Courses)
                   .HasForeignKey(c => c.Top_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Department)
                   .WithMany(d => d.Courses)
                   .HasForeignKey(c => c.Dept_Id)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Course_Insts)
                   .WithOne(ci => ci.Course)
                   .HasForeignKey(ci => ci.Crs_Id);

            builder.HasMany(c => c.Stud_Courses)
                   .WithOne(sc => sc.Course)
                   .HasForeignKey(sc => sc.Crs_Id);
        }
    }
}
