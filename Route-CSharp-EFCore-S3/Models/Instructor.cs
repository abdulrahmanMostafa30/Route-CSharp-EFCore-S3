using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;


namespace Route_CSharp_EFCore_S3.Models
{
    public class Instructor
    {
        public int Ins_Id { get; set; }

        public string Name { get; set; }

        public decimal Salary { get; set; }

        public string Address { get; set; }
        public decimal Bonus { get; set; }

        public decimal HourRate { get; set; }

        public int Dept_Id { get; set; }

        public virtual Department Department { get; set; }
        public virtual ICollection<Course_Inst> Course_Insts { get; set; } = new HashSet<Course_Inst>();
    }
}
