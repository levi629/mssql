using System.ComponentModel.DataAnnotations;

namespace lab4_5.Models
{
    public class Branch
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public ICollection<Worker> Workers { get; set; }
    }
}
