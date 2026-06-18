using System;
using System.Collections.Generic;

namespace yolkCRM.Models.POCO;

public partial class PaymentType
{
    public int PkPaymentType { get; set; }

    public string Name { get; set; } = null!;
}
