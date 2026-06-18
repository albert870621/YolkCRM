using System;
using System.Collections.Generic;

namespace yolkCRM.Models.POCO;

public partial class Role
{
    public Guid PkRole { get; set; }

    public string Name { get; set; } = null!;

    public string ZhName { get; set; } = null!;

    public bool IsDelete { get; set; }

    public DateTime CreateTime { get; set; }

    public DateTime? UpdateTime { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
}
