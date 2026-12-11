using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class VwFeeDefaulter
{
    public int InvoiceId { get; set; }

    public string RollNumber { get; set; } = null!;

    public string StudentName { get; set; } = null!;

    public decimal Amount { get; set; }

    public decimal Paid { get; set; }

    public decimal? Balance { get; set; }

    public DateOnly? DueDate { get; set; }

    public string Status { get; set; } = null!;
}
