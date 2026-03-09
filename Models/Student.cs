using System.ComponentModel.DataAnnotations;

namespace StudentAssignment.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public string Name { get; set; }

        public int Age { get; set; }    

        [Required]
        public string Email { get; set; }
    }
}
