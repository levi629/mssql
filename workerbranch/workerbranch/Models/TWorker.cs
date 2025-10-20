using System;
using System.Collections.Generic;

namespace workerbranch.Models;

public partial class TWorker
{
    public int Wid { get; set; }

    public string Wname { get; set; } = null!;

    public int Bid { get; set; }

    public virtual TBranch BidNavigation { get; set; } = null!;
}
