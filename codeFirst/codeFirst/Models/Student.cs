using System.ComponentModel.DataAnnotations;

namespace codeFirst.Models
{
    public class Student
    {
        [Key]
        public int SId { get; set; }
        public string sname { get; set; }

        // Foreign Key (many students can have one teacher)
        public int TeacherId { get; set; }

        // Navigation property (Each student has one teacher)
        public Teacher Teacher { get; set; }
    }
    

}
