using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace Leads.Migrations
{
    public partial class AddInsuranceFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // שדות ביטוח דירה
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Leads",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HomeInsuranceType",
                table: "Leads",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResidenceType",
                table: "Leads",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HomeSize",
                table: "Leads",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ContentInsuranceAmount",
                table: "Leads",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasJewelry",
                table: "Leads",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MortgageBank",
                table: "Leads",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            // שדות ביטוח רכב
            migrationBuilder.AddColumn<DateTime>(
                name: "OwnerBirthDate",
                table: "Leads",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PolicyStartDate",
                table: "Leads",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DrivingLicenseYears",
                table: "Leads",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LicensePlateNumber",
                table: "Leads",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleType",
                table: "Leads",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InsurancePremium",
                table: "Leads",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LienCompany",
                table: "Leads",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VehicleYear",
                table: "Leads",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleSecurity",
                table: "Leads",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasInsuranceHistory",
                table: "Leads",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InsuranceHistoryYears",
                table: "Leads",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverType",
                table: "Leads",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CarInsuranceType",
                table: "Leads",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // שדות ביטוח דירה
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "HomeInsuranceType",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "ResidenceType",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "HomeSize",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "ContentInsuranceAmount",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "HasJewelry",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "MortgageBank",
                table: "Leads");

            // שדות ביטוח רכב
            migrationBuilder.DropColumn(
                name: "OwnerBirthDate",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "PolicyStartDate",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "DrivingLicenseYears",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "LicensePlateNumber",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "VehicleType",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "InsurancePremium",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "LienCompany",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "VehicleYear",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "VehicleSecurity",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "HasInsuranceHistory",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "InsuranceHistoryYears",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "DriverType",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "CarInsuranceType",
                table: "Leads");
        }
    }
} 