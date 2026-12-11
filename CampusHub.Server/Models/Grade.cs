using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Grade
{
    public int EnrollmentId { get; set; }

    public decimal? FinalPercentage { get; set; }

    public string? LetterGrade { get; set; }

    public decimal? GradePoints { get; set; }

    public virtual Enrollment Enrollment { get; set; } = null!;

    public virtual GradeScale? LetterGradeNavigation { get; set; }
}
