using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace lab11.Models;

[Table("t_teacher")]
public partial class TTeacher
{
    [Key]
    [Column("tid")]
    public int Tid { get; set; }

    [Column("tname")]
    [StringLength(50)]
    public string Tname { get; set; } = null!;

    [Column("hicheel")]
    [StringLength(50)]
    public string Hicheel { get; set; } = null!;

    [InverseProperty("TidNavigation")]
    public virtual ICollection<TClassroom> TClassrooms { get; set; } = new List<TClassroom>();
}
