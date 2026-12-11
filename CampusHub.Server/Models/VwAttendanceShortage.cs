using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class VwAttendanceShortage
{
    public string RollNumber { get; set; } = null!;

    public string StudentName { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public decimal? AttendancePercent { get; set; }
}
