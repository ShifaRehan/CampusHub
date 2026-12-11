using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class ProgramCourse
{
    public int ProgramId { get; set; }

    public int CourseId { get; set; }

    public bool IsMandatory { get; set; }

    public int? RecommendedSemester { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Program Program { get; set; } = null!;
}
