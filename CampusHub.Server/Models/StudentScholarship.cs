using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class StudentScholarship
{
    public int StudentId { get; set; }

    public int ScholarshipId { get; set; }

    public int SemesterId { get; set; }

    public virtual Scholarship Scholarship { get; set; } = null!;

    public virtual Semester Semester { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
