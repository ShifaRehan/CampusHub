using System;
using System.Collections.Generic;

namespace CampusHub.Server.Models;

public partial class AuditLog
{
    public int AuditId { get; set; }

    public string? TableName { get; set; }

    public string? Action { get; set; }

    public string? ChangedBy { get; set; }

    public DateTime ChangedAt { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }
}
