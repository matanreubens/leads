using System;
using System.Collections.Generic;

namespace Leads.Models;

public partial class Agent
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public bool? IsAdmin { get; set; }
    public bool? IsActive { get; set; }

    public string? PublicId { get; set; }

    public decimal CommissionPercentage { get; set; }

    public virtual ICollection<AgentToAdmin> AgentToAdminAdmins { get; set; } = new List<AgentToAdmin>();

    public virtual ICollection<AgentToAdmin> AgentToAdminAgents { get; set; } = new List<AgentToAdmin>();

    public virtual ICollection<LeadToAdmin> LeadToAdmins { get; set; } = new List<LeadToAdmin>();
}
