using System.ComponentModel.DataAnnotations;

namespace ASPTask.Models
{
    public class Course
    {
        [Key]
        public int IdCourse { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        [Required]
        public string Instructor {  get; set; }
        [Range(1,6)]
        public int CourseHours { get; set; }
        public ICollection <Student> std = new List <Student> ();
    }
}
