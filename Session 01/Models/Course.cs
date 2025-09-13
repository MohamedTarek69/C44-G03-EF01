using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_01.Models
{
    internal class Course
    {
        public int Id { get; set; }

        [Range(4, 6, ErrorMessage = "Duration should be between 4 and 6 months")]
        public int Duration { get; set; }

        [Column("CourseName")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Top_ID { get; set; }
    }
}
