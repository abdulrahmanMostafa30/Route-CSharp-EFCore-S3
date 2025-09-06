using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route_CSharp_EFCore_S3.Models;

namespace Route_CSharp_EFCore_S3.Configurations
{
    public class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.Ins_Id);

            builder.Property(i => i.Name)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(i => i.Salary)
                   .HasColumnType("decimal(10,2)");

            builder.Property(i => i.Bonus)
                   .HasColumnType("decimal(10,2)");

            builder.Property(i => i.HourRate)
                   .HasColumnType("decimal(10,2)");

            builder.Property(i => i.Address)
                   .HasMaxLength(100);

            // Relationships
            builder.HasOne(i => i.Department)
                   .WithMany(d => d.Instructors)
                   .HasForeignKey(i => i.Dept_Id);

            builder.HasMany(i => i.Course_Insts)
                   .WithOne(ci => ci.Instructor)
                   .HasForeignKey(ci => ci.Ins_Id);
        }
    }
}