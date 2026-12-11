using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Enrollment
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    public int OfferingId { get; set; }

    public DateOnly EnrollDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual Grade? Grade { get; set; }

    public virtual CourseOffering Offering { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual ICollection<StudentMark> StudentMarks { get; set; } = new List<StudentMark>();
}
