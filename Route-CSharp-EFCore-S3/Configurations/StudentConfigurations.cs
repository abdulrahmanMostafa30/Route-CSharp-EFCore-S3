using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route_CSharp_EFCore_S3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S3.Configurations
{
    namespace Route_CSharp_EFCore_S3.Configurations
    {
        public class StudentConfigurations : IEntityTypeConfiguration<Student>
        {
            public void Configure(EntityTypeBuilder<Student> builder)
            {
                builder.HasKey(s => s.St_Id);

                builder.Property(s => s.FName).HasMaxLength(50).IsRequired();
                builder.Property(s => s.LName).HasMaxLength(50).IsRequired();

                builder.HasOne(s => s.Department)
                       .WithMany(d => d.Students)
                       .HasForeignKey(s => s.Dept_Id);

                builder.HasMany(s => s.Stud_Courses)
                       .WithOne(sc => sc.Student)
                       .HasForeignKey(sc => sc.St_Id);
            }
        }
    }
}