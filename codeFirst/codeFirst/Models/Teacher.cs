using System.ComponentModel.DataAnnotations;

namespace codeFirst.Models
{
    public class Teacher
    {
        [Key]   
        public int tid { get; set; }
        public string tname { get; set; }

        // Navigation property (One teacher has many students)
        public ICollection<Student> Students { get; set; }
    }
}
