using System;
using System.Collections.Generic;

namespace yolkCRM.Models.POCO;

public partial class Township
{
    public Guid PkTownship { get; set; }

    public Guid FkCounty { get; set; }

    public string TownshipId { get; set; } = null!;

    public string TownName { get; set; } = null!;

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    public virtual County FkCountyNavigation { get; set; } = null!;
}
