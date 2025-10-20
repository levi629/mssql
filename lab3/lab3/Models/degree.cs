using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab3.Models
{
    public class degree
    {
        [Key]
        public int did { get; set; }
        [Display(Name ="Эрдмийн зэрэг")]
        public string name { get; set; }


        public virtual ICollection<bagsh>? bagshes { get; set; } = new List<bagsh>();
    }
}
