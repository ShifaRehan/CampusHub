using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Room
{
    public int BuildingId { get; set; }

    public string RoomNo { get; set; } = null!;

    public int? Capacity { get; set; }

    public string? RoomType { get; set; }

    public int RoomId { get; set; }

    public virtual Building Building { get; set; } = null!;

    public virtual ICollection<ClassSchedule> ClassSchedules { get; set; } = new List<ClassSchedule>();
}
