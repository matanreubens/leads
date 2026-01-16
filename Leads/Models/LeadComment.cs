using System;
using System.Collections.Generic;

namespace Leads.Models;

public partial class LeadComment
{
    public int Id { get; set; }

    public int LeadId { get; set; }

    public string Comment { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int CreatedById { get; set; }

    public string CreatedByName { get; set; } = null!;

    public virtual Lead Lead { get; set; } = null!;
}
