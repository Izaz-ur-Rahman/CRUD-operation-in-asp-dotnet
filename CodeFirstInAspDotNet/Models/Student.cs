using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstInAspDotNet.Models
{
    public class Student
    {
        [Key]

        public int Id { get; set; }
        [Column("Studentname",TypeName = "varchar(100)")]
        [Required]
        public string Name { get; set; }
        [Column("StudentGender", TypeName = "varchar(10)")]
        [Required]
        public string Gender { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public int Standard { get; set; }
    }
}
