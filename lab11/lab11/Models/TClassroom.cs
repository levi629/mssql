using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace lab11.Models;

[Table("t_classroom")]
public partial class TClassroom
{
    [Key]
    [Column("cid")]
    public int Cid { get; set; }

    [Column("cname")]
    [StringLength(50)]
    public string Cname { get; set; } = null!;

    [Column("tid")]
    public int Tid { get; set; }

    [InverseProperty("CidNavigation")]
    public virtual ICollection<TStudent> TStudents { get; set; } = new List<TStudent>();

    [ForeignKey("Tid")]
    [InverseProperty("TClassrooms")]
    public virtual TTeacher TidNavigation { get; set; } = null!;
}
