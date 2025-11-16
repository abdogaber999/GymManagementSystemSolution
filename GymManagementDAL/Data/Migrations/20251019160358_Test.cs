using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class Test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUserValidPhoneCheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUserValidPhoneCheck",
                table: "Members");

            migrationBuilder.AlterColumn<int>(
                name: "BuildingNumber",
                table: "Trainers",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "BuildingNumber",
                table: "Members",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddCheckConstraint(
                name: "GymUserValidPhoneCheck1",
                table: "Trainers",
                sql: "((Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%') AND LEN(Phone) = 11 AND Phone NOT LIKE '%[^0-9]%')");

            migrationBuilder.AddCheckConstraint(
                name: "GymUserValidPhoneCheck",
                table: "Members",
                sql: "((Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%') AND LEN(Phone) = 11 AND Phone NOT LIKE '%[^0-9]%')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUserValidPhoneCheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUserValidPhoneCheck",
                table: "Members");

            migrationBuilder.AlterColumn<string>(
                name: "BuildingNumber",
                table: "Trainers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "BuildingNumber",
                table: "Members",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddCheckConstraint(
                name: "GymUserValidPhoneCheck1",
                table: "Trainers",
                sql: "Phone = '01%' AND Phone NOT LIKE '%[^0-9]%'");

            migrationBuilder.AddCheckConstraint(
                name: "GymUserValidPhoneCheck",
                table: "Members",
                sql: "Phone = '01%' AND Phone NOT LIKE '%[^0-9]%'");
        }
    }
}
