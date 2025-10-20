using System;
using System.Collections.Generic;

namespace Crud.Models;

public partial class TBranch
{
    public int Bid { get; set; }

    public string Bname { get; set; } = null!;

    public virtual TWorker? TWorker { get; set; }
}
