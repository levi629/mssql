using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab3.Models
{
    public class Movie
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Mid { get; set; } 

        [Required(ErrorMessage = "Movie name is required.")]
        [StringLength(255, ErrorMessage = "Movie name cannot exceed 255 characters.")]
        public string Mname { get; set; } = string.Empty; // Movie Name

        [Range(0, 10, ErrorMessage = "Movie rating must be between 0 and 10.")]
        public float Mpoint { get; set; } 

 
        [ForeignKey(nameof(MovieCategory))]
        public int CatId { get; set; }

        public virtual MovieCategory? MovieCategory { get; set; }
    }
}
