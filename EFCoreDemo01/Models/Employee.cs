using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo01.Models
{

    public enum Grade
    {
        A = 1,
        B = 2,
        C = 3,
        D = 4,
        E = 5
    }

   // [Table("EmployeeTable")]
    public class Employee
    {
        [Key]
        public int Id { get; set; }  // Id , EmployeeId => Primary Key In DataBase Identity (1,1) 

        [MaxLength(10)]
        [MinLength(5)]
        [Length(5,10)]
        [StringLength( 10 , MinimumLength = 5)]
        [Column(TypeName = " varchar")]
        public string? Name { get; set; } // nvarchar( Max )

        [Required]
        [DataType(DataType.Currency)]
        [DeniedValues(0)]  
        public decimal Salary { get; set; }

        [Range(18,60)]
        [AllowedValues(25,22,23,24)]
        [DeniedValues(55,56,57,58,59,60)]
        public int Age { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [NotMapped]
        public int Test { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        public Grade Grade { get; set; }

        public string Address { get; set; }
    }
}
