using System;
using System.Collections.Generic;

namespace yolkCRM.Models.POCO;

public partial class Customer
{
    public Guid PK_CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public Guid FK_County { get; set; }

    public Guid FK_Township { get; set; }

    public string Address { get; set; } = null!;

    public string? Contactor { get; set; }

    public string? Phone { get; set; }

    public int BusinessType { get; set; }

    public int PaymentType { get; set; }

    public int Price { get; set; }

    public string Sales { get; set; } = null!;

    public DateOnly TransactionDate { get; set; }

    public string? Memo { get; set; }

    public bool IsDelete { get; set; }
}
