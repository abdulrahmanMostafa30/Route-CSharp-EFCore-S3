using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route_CSharp_EFCore_S3.Models;

namespace Route_CSharp_EFCore_S3.Configurations
{
    public class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.Dept_Id);

            builder.Property(d => d.Dept_Name)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(d => d.Location)
                   .HasMaxLength(100);

            builder.HasMany(d => d.Students)
                    .WithOne(s => s.Department)
                    .HasForeignKey(s => s.Dept_Id);

            builder.HasMany(d => d.Instructors)
                   .WithOne(i => i.Department)
                   .HasForeignKey(i => i.Dept_Id);

            builder.HasMany(d => d.Courses)
                   .WithOne(c => c.Department)
                   .HasForeignKey(c => c.Dept_Id);
        }
    }
}
