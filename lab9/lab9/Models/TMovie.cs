using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace lab9.Models;

[Table("t_movie")]
public partial class TMovie
{
    [Key]
    [Column("mid")]
    public int Mid { get; set; }

    [Column("mname")]
    [StringLength(50)]
    public string Mname { get; set; } = null!;

    [Column("cid")]
    public int Cid { get; set; }

    [ForeignKey("Cid")]
    [InverseProperty("TMovies")]
    public virtual TCategory CidNavigation { get; set; } = null!;
}
