using System;
using System.Collections.Generic;

namespace workerbranch.Models;

public partial class TBranch
{
    public int Bid { get; set; }

    public string? Bname { get; set; }

    public virtual ICollection<TWorker> TWorkers { get; set; } = new List<TWorker>();
}
