using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WebApplication19.Migrations
{
    public partial class gggyyiuuhjjh : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clsColleges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clsColleges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "clsEmplloys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clsEmplloys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "clsLevels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clsLevels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "clsTypeEmplloys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clsTypeEmplloys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "clsDeparments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClsCollegeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clsDeparments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_clsDeparments_clsColleges_ClsCollegeId",
                        column: x => x.ClsCollegeId,
                        principalTable: "clsColleges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "clsStudents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClsDeparmentId = table.Column<int>(type: "int", nullable: false),
                    ClsLevelId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clsStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_clsStudents_clsDeparments_ClsDeparmentId",
                        column: x => x.ClsDeparmentId,
                        principalTable: "clsDeparments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_clsStudents_clsLevels_ClsLevelId",
                        column: x => x.ClsLevelId,
                        principalTable: "clsLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "clsComplaints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateComplaint = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TitleComplaint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DetlisComplaint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeComplaint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StiteComplaint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClsStudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clsComplaints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_clsComplaints_clsStudents_ClsStudentId",
                        column: x => x.ClsStudentId,
                        principalTable: "clsStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "clsResponseComplaintss",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetilsProcess = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateProcessComplaint = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClsEmplloyId = table.Column<int>(type: "int", nullable: false),
                    ClsComplaintId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clsResponseComplaintss", x => x.Id);
                    table.ForeignKey(
                        name: "FK_clsResponseComplaintss_clsComplaints_ClsComplaintId",
                        column: x => x.ClsComplaintId,
                        principalTable: "clsComplaints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_clsResponseComplaintss_clsEmplloys_ClsEmplloyId",
                        column: x => x.ClsEmplloyId,
                        principalTable: "clsEmplloys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_clsComplaints_ClsStudentId",
                table: "clsComplaints",
                column: "ClsStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_clsDeparments_ClsCollegeId",
                table: "clsDeparments",
                column: "ClsCollegeId");

            migrationBuilder.CreateIndex(
                name: "IX_clsResponseComplaintss_ClsComplaintId",
                table: "clsResponseComplaintss",
                column: "ClsComplaintId");

            migrationBuilder.CreateIndex(
                name: "IX_clsResponseComplaintss_ClsEmplloyId",
                table: "clsResponseComplaintss",
                column: "ClsEmplloyId");

            migrationBuilder.CreateIndex(
                name: "IX_clsStudents_ClsDeparmentId",
                table: "clsStudents",
                column: "ClsDeparmentId");

            migrationBuilder.CreateIndex(
                name: "IX_clsStudents_ClsLevelId",
                table: "clsStudents",
                column: "ClsLevelId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "clsResponseComplaintss");

            migrationBuilder.DropTable(
                name: "clsTypeEmplloys");

            migrationBuilder.DropTable(
                name: "clsComplaints");

            migrationBuilder.DropTable(
                name: "clsEmplloys");

            migrationBuilder.DropTable(
                name: "clsStudents");

            migrationBuilder.DropTable(
                name: "clsDeparments");

            migrationBuilder.DropTable(
                name: "clsLevels");

            migrationBuilder.DropTable(
                name: "clsColleges");
        }
    }
}
