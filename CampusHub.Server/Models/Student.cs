using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public int PersonId { get; set; }

    public int ProgramId { get; set; }

    public string RollNumber { get; set; } = null!;

    public DateOnly AdmissionDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<Guardian> Guardians { get; set; } = new List<Guardian>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual Person Person { get; set; } = null!;

    public virtual Program Program { get; set; } = null!;

    public virtual ICollection<StudentScholarship> StudentScholarships { get; set; } = new List<StudentScholarship>();
}
