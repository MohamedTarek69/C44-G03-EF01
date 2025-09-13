using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_01.Models
{
    internal class Department
    {
        [Key]
        public int Dept_Id { get; set; }

        [Column("Dept_Name")]
        public string? Name { get; set; }
        public int Ins_ID { get; set; }

        [Column(TypeName = "datetime2")]
        [DataType(DataType.Date)]
        public DateTime HiringDate { get; set; }
    }
}
