using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int InvoiceId { get; set; }

    public decimal AmountPaid { get; set; }

    public DateOnly PaymentDate { get; set; }

    public string? Method { get; set; }

    public virtual Invoice Invoice { get; set; } = null!;
}
