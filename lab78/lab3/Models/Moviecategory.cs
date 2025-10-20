using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using lab3.Models;

namespace lab3.Models
{
    public class MovieCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CatId { get; set; } // Auto-increment Primary Key

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(255, ErrorMessage = "Category name cannot exceed 255 characters.")]
        public string CatName { get; set; } = string.Empty; // Category Name

        // Navigation property (1 Category -> Many Movies)
        public virtual ICollection<Movie> Movies { get; set; } = new HashSet<Movie>(); // Optimized initialization
    }
}
