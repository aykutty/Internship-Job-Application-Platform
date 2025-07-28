using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class AddNewFieldsToJobApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppliedPosition",
                table: "JobApplications",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ExtraInformation",
                table: "JobApplications",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceCompany",
                table: "JobApplications",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceEmail",
                table: "JobApplications",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceFirstAndLastname",
                table: "JobApplications",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferencePhoneNumber",
                table: "JobApplications",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferencePosition",
                table: "JobApplications",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkingType",
                table: "JobApplications",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppliedPosition",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ExtraInformation",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ReferenceCompany",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ReferenceEmail",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ReferenceFirstAndLastname",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ReferencePhoneNumber",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ReferencePosition",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "WorkingType",
                table: "JobApplications");
        }
    }
}
