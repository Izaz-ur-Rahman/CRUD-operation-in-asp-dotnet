using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstInAspDotNet.Models
{
    public class Teacher
    {
        [Key]
        public int TID { get; set; }
        [Column("TeacherName", TypeName = "varchar(100)")]
        public string TName { get; set; }
        [Column("TeacherAge")]
        public int TAge { get; set; }
        [Column("TeacherSalary")]
        public int Salary { get; set; }
    }
}