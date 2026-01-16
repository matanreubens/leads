using System;
using System.Collections.Generic;

namespace Leads.Models;

public partial class Lead
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? IdNumber { get; set; }

    public string? Phone { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public int? AgentId { get; set; }

    public string? InsuranceType { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Email { get; set; }

    public string? DocumentPath { get; set; }

    public string? Address { get; set; }

    public string? HomeInsuranceType { get; set; }

    public string? ResidenceType { get; set; }

    public int? HomeSize { get; set; }

    public decimal? ContentInsuranceAmount { get; set; }

    public bool? HasJewelry { get; set; }

    public string? MortgageBank { get; set; }

    public DateTime? OwnerBirthDate { get; set; }

    public DateTime? PolicyStartDate { get; set; }

    public int? DrivingLicenseYears { get; set; }

    public string? LicensePlateNumber { get; set; }

    public string? VehicleType { get; set; }

    public string? InsurancePremium { get; set; }

    public string? LienCompany { get; set; }

    public int? VehicleYear { get; set; }

    public string? VehicleSecurity { get; set; }

    public bool? HasInsuranceHistory { get; set; }

    public string? InsuranceHistoryYears { get; set; }

    public string? DriverType { get; set; }

    public string? CarInsuranceType { get; set; }

    public decimal? DealAmount { get; set; }

    public decimal? CommissionAmount { get; set; }

    public virtual ICollection<LeadComment> LeadComments { get; set; } = new List<LeadComment>();

    public virtual ICollection<LeadToAdmin> LeadToAdmins { get; set; } = new List<LeadToAdmin>();
}
