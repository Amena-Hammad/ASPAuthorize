using System.ComponentModel.DataAnnotations;

namespace ASPTask.Models
{
    public class Student
    {
        [Key]
        public int IdStudent { get; set; }
        [Required]
        public string FullName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Major {  get; set; }
        [Required]
        [Range(0,4.0)]
        public double GPA { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public ICollection<Course> course = new List<Course>();
    }
}
