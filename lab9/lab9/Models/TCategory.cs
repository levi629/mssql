using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace lab9.Models;

[Table("t_category")]
public partial class TCategory
{
    [Key]
    [Column("cid")]
    public int Cid { get; set; }

    [Column("cname")]
    [StringLength(50)]
    public string Cname { get; set; } = null!;

    [InverseProperty("CidNavigation")]
    public virtual ICollection<TMovie> TMovies { get; set; } = new List<TMovie>();
}
