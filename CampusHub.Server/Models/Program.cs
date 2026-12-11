using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Program
{
    public int ProgramId { get; set; }

    public int DepartmentId { get; set; }

    public string Name { get; set; } = null!;

    public string DegreeLevel { get; set; } = null!;

    public int DurationYears { get; set; }

    public int? TotalCredits { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();

    public virtual ICollection<ProgramCourse> ProgramCourses { get; set; } = new List<ProgramCourse>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
