using System;
using System.Collections.Generic;

namespace yolkCRM.Models.POCO;

public partial class Account
{
    public Guid PkUserId { get; set; }

    public Guid FkRole { get; set; }

    public string Email { get; set; } = null!;

    public string PW { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public bool IsActive { get; set; }

    public bool IsDelete { get; set; }

    public DateTime CreateTime { get; set; }

    public DateTime? UpdateTime { get; set; }

    public virtual ICollection<AccountLog> AccountLogs { get; set; } = new List<AccountLog>();

    public virtual Role FkRoleNavigation { get; set; } = null!;
}
