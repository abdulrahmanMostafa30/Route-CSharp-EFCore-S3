using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S3.Models
{
    public class Student
    {
        public int St_Id { get; set; }

        public string FName { get; set; }

        public string LName { get; set; }

        public int Age { get; set; }

        public string Address { get; set; }

        public int Dept_Id { get; set; }

        public virtual Department Department { get; set; }
        public virtual ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();
    }
}
