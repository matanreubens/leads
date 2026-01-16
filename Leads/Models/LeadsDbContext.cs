using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Leads.Models;

public partial class LeadsDbContext : DbContext
{
    public LeadsDbContext()
    {
    }

    public LeadsDbContext(DbContextOptions<LeadsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Agent> Agents { get; set; }

    public virtual DbSet<AgentToAdmin> AgentToAdmins { get; set; }

    public virtual DbSet<Lead> Leads { get; set; }

    public virtual DbSet<LeadComment> LeadComments { get; set; }

    public virtual DbSet<LeadDocument> LeadDocuments { get; set; }

    public virtual DbSet<LeadToAdmin> LeadToAdmins { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=LeadsDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true; Integrated security=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agent>(entity =>
        {
            entity.Property(e => e.CommissionPercentage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(500);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.PublicId).HasMaxLength(36);
        });

        modelBuilder.Entity<AgentToAdmin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AgentToA__3214EC07A1B4F8C9");

            entity.ToTable("AgentToAdmin");

            entity.HasIndex(e => e.AdminId, "IX_AgentToAdmin_AdminId");

            entity.HasIndex(e => e.AgentId, "IX_AgentToAdmin_AgentId");

            entity.HasOne(d => d.Admin).WithMany(p => p.AgentToAdminAdmins)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AgentToAdmin_Admin");

            entity.HasOne(d => d.Agent).WithMany(p => p.AgentToAdminAgents)
                .HasForeignKey(d => d.AgentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AgentToAdmin_Agent");
        });

        modelBuilder.Entity<Lead>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.CarInsuranceType).HasMaxLength(50);
            entity.Property(e => e.CommissionAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ContentInsuranceAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DealAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DocumentPath).HasMaxLength(255);
            entity.Property(e => e.DriverType).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.HomeInsuranceType).HasMaxLength(50);
            entity.Property(e => e.IdNumber).HasMaxLength(20);
            entity.Property(e => e.InsuranceHistoryYears).HasMaxLength(50);
            entity.Property(e => e.InsurancePremium).HasMaxLength(100);
            entity.Property(e => e.InsuranceType).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.LicensePlateNumber).HasMaxLength(20);
            entity.Property(e => e.LienCompany).HasMaxLength(100);
            entity.Property(e => e.MortgageBank).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.ResidenceType).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.VehicleSecurity).HasMaxLength(255);
            entity.Property(e => e.VehicleType).HasMaxLength(50);
        });

        modelBuilder.Entity<LeadComment>(entity =>
        {
            entity.HasIndex(e => e.LeadId, "IX_LeadComments_LeadId");

            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CreatedByName).HasMaxLength(100);

            entity.HasOne(d => d.Lead).WithMany(p => p.LeadComments)
                .HasForeignKey(d => d.LeadId)
                .HasConstraintName("FK_LeadComments_Leads");
        });

        modelBuilder.Entity<LeadDocument>(entity =>
        {
            entity.HasIndex(e => e.LeadId, "IX_LeadDocuments_LeadId");

            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FilePath).HasMaxLength(500);
        });

        modelBuilder.Entity<LeadToAdmin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LeadToAd__3214EC07E278EEC4");

            entity.ToTable("LeadToAdmin");

            entity.HasIndex(e => e.AdminId, "IX_LeadToAdmin_AdminId");

            entity.HasIndex(e => e.LeadId, "IX_LeadToAdmin_LeadId");

            entity.HasOne(d => d.Admin).WithMany(p => p.LeadToAdmins)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeadToAdmin_Admin");

            entity.HasOne(d => d.Lead).WithMany(p => p.LeadToAdmins)
                .HasForeignKey(d => d.LeadId)
                .HasConstraintName("FK_LeadToAdmin_Lead");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
