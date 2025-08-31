using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class key : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Employee_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Employee_Full_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Phone = table.Column<long>(type: "bigint", nullable: false),
                    Employee_Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Join_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Employee_Experience = table.Column<int>(type: "int", nullable: false),
                    Employee_Career_Level = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Skill = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Offshore_Start_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Offshore_End_Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Employee_ID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    User_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    User_First_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.User_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
