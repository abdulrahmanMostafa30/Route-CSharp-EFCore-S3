using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S3.Models
{
    public class Course_Inst
    {
        public int Crs_Id { get; set; }
        public int Ins_Id { get; set; }

        public string Evaluation { get; set; }

        public virtual Course Course { get; set; }
        public virtual Instructor Instructor { get; set; }
    }
}
