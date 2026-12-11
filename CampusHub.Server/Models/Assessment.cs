using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Assessment
{
    public int AssessmentId { get; set; }

    public int OfferingId { get; set; }

    public string Type { get; set; } = null!;

    public decimal TotalMarks { get; set; }

    public decimal Weightage { get; set; }

    public virtual CourseOffering Offering { get; set; } = null!;

    public virtual ICollection<StudentMark> StudentMarks { get; set; } = new List<StudentMark>();
}
