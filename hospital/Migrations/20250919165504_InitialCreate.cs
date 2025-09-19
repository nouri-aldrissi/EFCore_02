using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hospital.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consultants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Drugs",
                columns: table => new
                {
                    Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dosage = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drugs", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Drug_Brands",
                columns: table => new
                {
                    Code = table.Column<int>(type: "int", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drug_Brands", x => new { x.Code, x.Brand });
                    table.ForeignKey(
                        name: "FK_Drug_Brands_Drugs_Code",
                        column: x => x.Code,
                        principalTable: "Drugs",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Nurse_Drug_Patients",
                columns: table => new
                {
                    Pat_Id = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Time = table.Column<TimeOnly>(type: "time", nullable: false),
                    Nur_Num = table.Column<int>(type: "int", nullable: false),
                    Druf_Cod = table.Column<int>(type: "int", nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nurse_Drug_Patients", x => new { x.Pat_Id, x.Date, x.Time });
                    table.ForeignKey(
                        name: "FK_Nurse_Drug_Patients_Drugs_Druf_Cod",
                        column: x => x.Druf_Cod,
                        principalTable: "Drugs",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Nurses",
                columns: table => new
                {
                    Number = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ward_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nurses", x => x.Number);
                });

            migrationBuilder.CreateTable(
                name: "Wards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nurse_Num = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wards_Nurses_Nurse_Num",
                        column: x => x.Nurse_Num,
                        principalTable: "Nurses",
                        principalColumn: "Number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ward_Id = table.Column<int>(type: "int", nullable: false),
                    Con_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patients_Consultants_Con_Id",
                        column: x => x.Con_Id,
                        principalTable: "Consultants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Patients_Wards_Ward_Id",
                        column: x => x.Ward_Id,
                        principalTable: "Wards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Patient_Cons",
                columns: table => new
                {
                    Con_Id = table.Column<int>(type: "int", nullable: false),
                    Pat_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patient_Cons", x => new { x.Con_Id, x.Pat_Id });
                    table.ForeignKey(
                        name: "FK_Patient_Cons_Consultants_Con_Id",
                        column: x => x.Con_Id,
                        principalTable: "Consultants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patient_Cons_Patients_Pat_Id",
                        column: x => x.Pat_Id,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Nurse_Drug_Patients_Druf_Cod",
                table: "Nurse_Drug_Patients",
                column: "Druf_Cod");

            migrationBuilder.CreateIndex(
                name: "IX_Nurse_Drug_Patients_Nur_Num",
                table: "Nurse_Drug_Patients",
                column: "Nur_Num");

            migrationBuilder.CreateIndex(
                name: "IX_Nurses_Ward_Id",
                table: "Nurses",
                column: "Ward_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_Cons_Pat_Id",
                table: "Patient_Cons",
                column: "Pat_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Con_Id",
                table: "Patients",
                column: "Con_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Ward_Id",
                table: "Patients",
                column: "Ward_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Wards_Nurse_Num",
                table: "Wards",
                column: "Nurse_Num");

            migrationBuilder.AddForeignKey(
                name: "FK_Nurse_Drug_Patients_Nurses_Nur_Num",
                table: "Nurse_Drug_Patients",
                column: "Nur_Num",
                principalTable: "Nurses",
                principalColumn: "Number",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Nurse_Drug_Patients_Patients_Pat_Id",
                table: "Nurse_Drug_Patients",
                column: "Pat_Id",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Nurses_Wards_Ward_Id",
                table: "Nurses",
                column: "Ward_Id",
                principalTable: "Wards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wards_Nurses_Nurse_Num",
                table: "Wards");

            migrationBuilder.DropTable(
                name: "Drug_Brands");

            migrationBuilder.DropTable(
                name: "Nurse_Drug_Patients");

            migrationBuilder.DropTable(
                name: "Patient_Cons");

            migrationBuilder.DropTable(
                name: "Drugs");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Consultants");

            migrationBuilder.DropTable(
                name: "Nurses");

            migrationBuilder.DropTable(
                name: "Wards");
        }
    }
}
