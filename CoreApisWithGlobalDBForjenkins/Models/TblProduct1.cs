using System;
using System.Collections.Generic;

namespace CoreApisWithGlobalDBForjenkins.Models;

public partial class TblProduct1
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public double Rate { get; set; }

    public int Gst { get; set; }

    public int? StockQuantity { get; set; }
}
