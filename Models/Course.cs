using System.ComponentModel.DataAnnotations;

namespace UCMS.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Course Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Course Code")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Instructor")]
        public string Instructor { get; set; } = string.Empty;

        [Display(Name = "Credits")]
        public int Credits { get; set; }
    }
}
