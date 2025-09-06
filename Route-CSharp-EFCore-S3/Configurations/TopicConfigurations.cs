using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route_CSharp_EFCore_S3.Models;

namespace Route_CSharp_EFCore_S3.Configurations
{
    public class TopicConfigurations : IEntityTypeConfiguration<Topic>
    {
        public void Configure(EntityTypeBuilder<Topic> builder)
        {
            builder.HasKey(t => t.Top_Id);

            builder.Property(t => t.Top_Name)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasMany(t => t.Courses)
                      .WithOne(c => c.Topic)
                      .HasForeignKey(c => c.Top_Id);
        }
    }
}
