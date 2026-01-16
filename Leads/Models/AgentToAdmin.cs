using System;
using System.Collections.Generic;

namespace Leads.Models;

public partial class AgentToAdmin
{
    public int Id { get; set; }

    public int AdminId { get; set; }

    public int AgentId { get; set; }

    public virtual Agent Admin { get; set; } = null!;

    public virtual Agent Agent { get; set; } = null!;
}
