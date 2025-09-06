using Microsoft.EntityFrameworkCore;
using Route_CSharp_EFCore_S3.Contexts;
using Route_CSharp_EFCore_S3.Models;
using System;

namespace Route_CSharp_EFCore_S3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ItiContext();
            // 1- Add Department
            var dept = new Department { Dept_Name = "CS", Location = "Cairo", HiringDate = DateTime.Now };
            context.Departments.Add(dept);
            context.SaveChanges();

            // 2- Add Topic 
            var topic = new Topic { Top_Name = "Programming Basics" };
            context.Topics.Add(topic);
            context.SaveChanges();

            // 3- Add Student
            var student = new Student { FName = "Ahmed", LName = "Ali", Age = 27, Address = "Cairo", Dept_Id = dept.Dept_Id };
            context.Students.Add(student);
            context.SaveChanges();

            // 4- Add Course
            var course = new Course { Crs_Name = "C#", Description = "Intro", Duration = 30, Dept_Id = dept.Dept_Id, Top_Id = topic.Top_Id };
            context.Courses.Add(course);
            context.SaveChanges();

            // 5- Add Instructor
            var instructor = new Instructor { Name = "Dr. Mohamed", Salary = 10000, Bonus = 2000, HourRate = 150, Address = "Alex", Dept_Id = dept.Dept_Id };
            context.Instructors.Add(instructor);
            context.SaveChanges();

            // 6- Assign Instructor to Course
            var courseInst = new Course_Inst { Crs_Id = course.Crs_Id, Ins_Id = instructor.Ins_Id, Evaluation = "Excellent" };
            context.Course_Insts.Add(courseInst);
            context.SaveChanges();

            // 7- Select Students
            var students = context.Students.ToList();
            foreach (var s in students)
            {
                Console.WriteLine($"Student: {s.FName} {s.LName}, Age: {s.Age}, Address: {s.Address}");
            }

            // 8- Update Student
            student.Address = "Giza";
            context.Students.Update(student);
            context.SaveChanges();

            // 9- Select with Eager Loading
            var studentsWithDept = context.Students
                .Include(s => s.Department)
                .Include(s => s.Stud_Courses)
                    .ThenInclude(sc => sc.Course)
                .ToList();

            foreach (var s in studentsWithDept)
            {
                Console.WriteLine($"{s.FName} {s.LName} - Dept: {s.Department?.Dept_Name}");
            }

            // 10- Select with Lazy Loading
            var firstStudent = context.Students.FirstOrDefault();
            if (firstStudent != null)
            {
                Console.WriteLine($"Lazy -> {firstStudent.FName} {firstStudent.LName} Dept: {firstStudent.Department?.Dept_Name}");
            }

            // 11- Delete Student
            context.Students.Remove(student);
            context.SaveChanges();

            Console.WriteLine("=== Done ===");
        }
    }
}
