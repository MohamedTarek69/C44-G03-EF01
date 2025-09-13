using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_01.Models
{
    [Table("Course_Instructor")]
    internal class Course_Inst
    {
        [Key]
        public int inst_ID { get; set; }
        public int Course_ID { get; set; }

        [Range(1, 10, ErrorMessage = "Evaluate must be between 1 and 10")]
        [Column(TypeName = "int")]
        public int evaluate { get; set; }
    }
}
