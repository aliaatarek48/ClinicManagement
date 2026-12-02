using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicManagement.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddArabicNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullNameAr",
                table: "Doctors",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Clinics",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SpecialtyAr",
                table: "Clinics",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            // Existing rows: copy the English values so the unique index can be created.
            // Then enter the real Arabic names through the API.
            migrationBuilder.Sql("UPDATE Clinics SET NameAr = Name, SpecialtyAr = Specialty");
            migrationBuilder.Sql("UPDATE Doctors SET FullNameAr = FullName");

            migrationBuilder.CreateIndex(
                name: "IX_Clinics_NameAr",
                table: "Clinics",
                column: "NameAr",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clinics_NameAr",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "FullNameAr",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "SpecialtyAr",
                table: "Clinics");
        }
    }
}
