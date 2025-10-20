using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace lab22.Models;

public partial class Worker
{
    public int Wid { get; set; }

    public string? Wname { get; set; }

    public int? Bid { get; set; }

    [Display(Name ="Салбар")]
    public virtual Branch? BidNavigation { get; set; }
}
