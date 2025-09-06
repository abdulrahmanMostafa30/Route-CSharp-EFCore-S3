using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S3.Models
{
    public class Stud_Course
    {
        public int St_Id { get; set; }
        public int Crs_Id { get; set; }

        [Range(0, 100)]
        public int Grade { get; set; }

        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
