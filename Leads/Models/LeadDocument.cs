using System;
using System.Collections.Generic;

namespace Leads.Models;

public partial class LeadDocument
{
    public int Id { get; set; }

    public int LeadId { get; set; }

    public string FileName { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public DateTime UploadDate { get; set; }
}
