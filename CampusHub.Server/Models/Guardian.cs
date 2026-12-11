using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Guardian
{
    public int GuardianId { get; set; }

    public int StudentId { get; set; }

    public string Name { get; set; } = null!;

    public string? Relation { get; set; }

    public string? Phone { get; set; }

    public virtual Student Student { get; set; } = null!;
}
