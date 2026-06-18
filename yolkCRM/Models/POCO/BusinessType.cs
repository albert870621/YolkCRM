using System;
using System.Collections.Generic;

namespace yolkCRM.Models.POCO;

public partial class BusinessType
{
    public int PkBussinessType { get; set; }

    public string Name { get; set; } = null!;

    public string? Memo { get; set; }
}
