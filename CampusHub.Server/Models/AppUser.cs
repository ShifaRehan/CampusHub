using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class AppUser
{
    public int UserId { get; set; }

    public int PersonId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
