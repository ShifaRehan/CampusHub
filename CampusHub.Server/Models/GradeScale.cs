using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class GradeScale
{
    public string LetterGrade { get; set; } = null!;

    public decimal MinPercent { get; set; }

    public decimal MaxPercent { get; set; }

    public decimal GradePoints { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
