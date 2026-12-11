using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Scholarship
{
    public int ScholarshipId { get; set; }

    public string Name { get; set; } = null!;

    public decimal DiscountPercent { get; set; }

    public virtual ICollection<StudentScholarship> StudentScholarships { get; set; } = new List<StudentScholarship>();
}
