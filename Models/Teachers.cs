using System.ComponentModel.DataAnnotations;

namespace StudentAssignment.Models
{
    public class Teachers
    {
        [Key]
        public int Tid { get; set; } 

        [Required]
        public string Tname { get; set; }

        [Required]
        public string Dept   { get; set; }

        public int Salary { get; set; } 
    }
}
