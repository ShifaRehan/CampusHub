using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Department
{
    public int DepartmentId { get; set; }

    public int FacultyId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Faculty Faculty { get; set; } = null!;

    public virtual ICollection<Program> Programs { get; set; } = new List<Program>();
}
