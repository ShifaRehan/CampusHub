using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class Building
{
    public int BuildingId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
