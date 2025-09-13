using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_01.Models
{
    // Model - Entity - Domain Model - POCO [Plain Old CLR Object]
    //Properties only
    #region By Convention
    //    //By Convention
    //    internal class Emploee
    //    {
    //        // Public Numeric Property Named as [Id - EmployeeId] => PK
    //        // Automatically Assumed to be PK of Table
    //        // Not Allow Null
    //        // Id Mapped to int Pk with identity Constraint (1,1)
    //        public int Id { get; set; }
    //        // Nullable Ref Type
    //        // String? is Mapped to nvarchar(max) Allow Null => 0.9
    //        public string? EmpName { get; set; }
    //        // Value Type
    //        // Not Allow Null
    //        // decimal is Mapped to decimal(18,2) not Allow null
    //        public decimal Salary { get; set; }
    //        // Value type
    //        // int Is Mapped to int not Allow null
    //        public int Age { get; set; }
    //    } 

    #endregion

    #region Data Annotation
    //By Data Annotation
    [Table("Hamada")]
    internal class Emploee
    {
        // Public Numeric Property Named as [Id - EmployeeId] => PK
        // Automatically Assumed to be PK of Table
        // Not Allow Null
        // Id Mapped to int Pk with identity Constraint (1,1)
        [Key]
        public int EmpId { get; set; }
        // Nullable Ref Type
        // String? is Mapped to nvarchar(max) Allow Null => 0.9
        [Required]
        [Column("EmployeeName", TypeName = "varchar")]
        //[MaxLength(50,ErrorMessage ="Name Of Employee Must Be Less Than 51 Char")]
        //[MinLength(3,ErrorMessage ="Name Of Employee Must Be More Than 3 Char")]
        [StringLength(50,MinimumLength =3,ErrorMessage ="Name Of Employee Must Be Between 3 and 50 Char")]
        //[Length(3,50)]
        public string Name { get; set; }
        // Value Type
        // Not Allow Null
        // decimal is Mapped to decimal(18,2) not Allow null
        [Column("EmployeeSalary",TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }
        // Value type
        // int Is Mapped to int not Allow null
        [Range(18,60)]
        //[AllowedValues(25,30,22,50,60)]
        //[DeniedValues(25,30,22,50,60)]
        public int Age { get; set; }

        [Phone] //to check Value Before Store in DB
        [DataType(DataType.PhoneNumber)] // to display the value as phone number
        public string PhoneNumber { get; set; }

        [DataType(DataType.Password)] // to display the value as password
        public string Password { get; set; }

        [EmailAddress] //to check Value Before Store in DB
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }

    #endregion

}
