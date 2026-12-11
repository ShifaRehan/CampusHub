using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public int PersonId { get; set; }

    public int DepartmentId { get; set; }

    public string? Designation { get; set; }

    public string EmployeeType { get; set; } = null!;

    public DateOnly? HireDate { get; set; }

    public decimal? Salary { get; set; }

    public virtual ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();

    public virtual Department Department { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
