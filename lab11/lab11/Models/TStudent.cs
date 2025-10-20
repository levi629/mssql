using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace lab11.Models;

[Table("t_student")]
public partial class TStudent
{
    [Key]
    [Column("sid")]
    public int Sid { get; set; }

    [Column("sname")]
    [StringLength(50)]
    public string Sname { get; set; } = null!;

    [Column("cid")]
    public int Cid { get; set; }

    [ForeignKey("Cid")]
    [InverseProperty("TStudents")]
    public virtual TClassroom CidNavigation { get; set; } = null!;
}
