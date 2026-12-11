using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Invoice
{
    public int InvoiceId { get; set; }

    public int StudentId { get; set; }

    public int SemesterId { get; set; }

    public decimal Amount { get; set; }

    public DateOnly? DueDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Semester Semester { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
