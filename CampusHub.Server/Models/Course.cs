using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public int DepartmentId { get; set; }

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public int CreditHours { get; set; }

    public virtual ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<ProgramCourse> ProgramCourses { get; set; } = new List<ProgramCourse>();

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<Course> PrerequisiteCourses { get; set; } = new List<Course>();
}
