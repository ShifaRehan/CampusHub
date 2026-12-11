using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class ClassSchedule
{
    public int ScheduleId { get; set; }

    public int OfferingId { get; set; }

    public int RoomId { get; set; }

    public string DayOfWeek { get; set; } = null!;

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public virtual CourseOffering Offering { get; set; } = null!;

    public virtual Room Room { get; set; } = null!;
}
