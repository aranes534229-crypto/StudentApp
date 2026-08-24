using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public required string FullName { get; set; }

        public int Age { get; set; }

        public required string Course { get; set; }
    }
}