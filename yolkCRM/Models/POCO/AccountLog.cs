using System;
using System.Collections.Generic;

namespace yolkCRM.Models.POCO;

public partial class AccountLog
{
    public Guid PkLogId { get; set; }

    public Guid FkUserId { get; set; }

    public DateTime LastLoginTime { get; set; }

    public string Ip { get; set; } = null!;

    public bool IsSuccess { get; set; }

    public virtual Account FkUser { get; set; } = null!;
}
