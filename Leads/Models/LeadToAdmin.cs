using System;
using System.Collections.Generic;

namespace Leads.Models;

public partial class LeadToAdmin
{
    public int Id { get; set; }

    public int LeadId { get; set; }

    public int AdminId { get; set; }

    public virtual Agent Admin { get; set; } = null!;

    public virtual Lead Lead { get; set; } = null!;
}
