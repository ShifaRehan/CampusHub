using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class CourseOffering
{
    public int OfferingId { get; set; }

    public int CourseId { get; set; }

    public int SemesterId { get; set; }

    public int InstructorId { get; set; }

    public int Capacity { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    public virtual ICollection<ClassSchedule> ClassSchedules { get; set; } = new List<ClassSchedule>();

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual Employee Instructor { get; set; } = null!;

    public virtual Semester Semester { get; set; } = null!;
}
