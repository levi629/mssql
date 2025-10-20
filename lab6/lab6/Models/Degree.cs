using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab6.Models
{
    public class Degree
    {
        [Key]
        [Column("did", Order = 1)]
        public int Did { get; set; } 

        [Required]
        [MaxLength(100)]
        [Column("dname", Order = 2)]
        public string Dname { get; set; } 

        public ICollection<Teacher> Teachers { get; set; }
    }
}
