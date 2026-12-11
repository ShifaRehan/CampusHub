using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class StudentMark
{
    public int EnrollmentId { get; set; }

    public int AssessmentId { get; set; }

    public decimal ObtainedMarks { get; set; }

    public virtual Assessment Assessment { get; set; } = null!;

    public virtual Enrollment Enrollment { get; set; } = null!;
}
