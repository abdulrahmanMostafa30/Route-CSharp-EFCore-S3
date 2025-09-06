using Microsoft.EntityFrameworkCore;
using Route_CSharp_EFCore_S3.Configurations;
using Route_CSharp_EFCore_S3.Configurations.Route_CSharp_EFCore_S3.Configurations;
using Route_CSharp_EFCore_S3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
namespace Route_CSharp_EFCore_S3.Contexts
{
    public class ItiContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Course_Inst> Course_Insts { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ItiDB;Integrated Security=True;TrustServerCertificate=True;").UseLazyLoadingProxies();
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

    }
}
