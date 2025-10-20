using System;
using System.Collections.Generic;

namespace Crud.Models;

public partial class TWorker
{
    public int Wid { get; set; }

    public string Wname { get; set; } = null!;

    public int Bid { get; set; }

    public virtual TBranch WidNavigation { get; set; } = null!;
}
