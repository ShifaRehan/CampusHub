using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class VwStudentTranscript
{
    public int StudentId { get; set; }

    public string RollNumber { get; set; } = null!;

    public string StudentName { get; set; } = null!;

    public string Semester { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public int CreditHours { get; set; }

    public decimal? FinalPercentage { get; set; }

    public string? LetterGrade { get; set; }

    public decimal? GradePoints { get; set; }
}
