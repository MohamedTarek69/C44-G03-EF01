using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_01.Models
{
    [Table("Student_Course")]
    internal class Stud_Course
    {
        [Key]
        public int Stud_Course_ID { get; set; }
        public int stud_ID { get; set; }
        public int Course_ID { get; set; }
        [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100")]
        [Column(TypeName = "int")]
        public int Grade { get; set; }
    }
}
