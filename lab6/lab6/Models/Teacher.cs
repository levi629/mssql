using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab6.Models
{
    public class Teacher
    {
        [Key]
        [Column("tid", Order = 1)]
        public int Tid { get; set; }  

        [Required]
        [Column("tname", Order = 2)]
        [MaxLength(100)]
        public string Tname { get; set; }  

        [Range(1, 100)]
        [Column("tage", Order = 3)]
        public int Age { get; set; }

        [DataType(DataType.Date)]
        [Column("bdate", Order = 4)]
        public DateTime BirthDate { get; set; }
        [Required]
        [Column("taddress", Order = 5)]
        public Address Address { get; set; } = new Address();

        [ForeignKey("Degree")]
        public int Did { get; set; }

        public Degree Degree { get; set; }
    }
    [ComplexType]
    public class Address
    {
        [Required]
        public string Street { get; set; }

        [Required]
        public string City { get; set; }
    }
}
