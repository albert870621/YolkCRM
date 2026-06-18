using System;
using System.Collections.Generic;

namespace yolkCRM.Models.POCO;

public partial class County
{
    public Guid PkCounty { get; set; }

    /// <summary>
    /// 縣市代碼
    /// </summary>
    public string CountyId { get; set; } = null!;

    /// <summary>
    /// 縣市名稱
    /// </summary>
    public string CountyName { get; set; } = null!;

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    public virtual ICollection<Township> Townships { get; set; } = new List<Township>();
}
