using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class VwClassTimetable
{
    public string Semester { get; set; } = null!;

    public string DayOfWeek { get; set; } = null!;

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Instructor { get; set; } = null!;

    public string Building { get; set; } = null!;

    public string RoomNo { get; set; } = null!;
}
