using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class FeeStructure
{
    public int FeeStructureId { get; set; }

    public int ProgramId { get; set; }

    public int SemesterId { get; set; }

    public decimal TuitionFee { get; set; }

    public decimal OtherCharges { get; set; }

    public virtual Program Program { get; set; } = null!;

    public virtual Semester Semester { get; set; } = null!;
}
