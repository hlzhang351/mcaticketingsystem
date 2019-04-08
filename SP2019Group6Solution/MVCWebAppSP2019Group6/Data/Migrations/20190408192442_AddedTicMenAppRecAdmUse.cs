using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MVCWebAppSP2019Group6.Data.Migrations
{
    public partial class AddedTicMenAppRecAdmUse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IssuedBy_Staff_StaffID",
                table: "IssuedBy");

            migrationBuilder.DropForeignKey(
                name: "FK_IssuedBy_Ticket_TicketID",
                table: "IssuedBy");

            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_Staff_StaffID",
                table: "Ticket");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Staff",
                table: "Staff");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IssuedBy",
                table: "IssuedBy");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "Ticket");

            migrationBuilder.RenameTable(
                name: "Ticket",
                newName: "Tickets");

            migrationBuilder.RenameTable(
                name: "Staff",
                newName: "Staffs");

            migrationBuilder.RenameTable(
                name: "IssuedBy",
                newName: "IssuedBys");

            migrationBuilder.RenameIndex(
                name: "IX_Ticket_StaffID",
                table: "Tickets",
                newName: "IX_Tickets_StaffID");

            migrationBuilder.RenameColumn(
                name: "Lastname",
                table: "Staffs",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "Firstname",
                table: "Staffs",
                newName: "FirstName");

            migrationBuilder.RenameIndex(
                name: "IX_IssuedBy_TicketID",
                table: "IssuedBys",
                newName: "IX_IssuedBys_TicketID");

            migrationBuilder.RenameIndex(
                name: "IX_IssuedBy_StaffID",
                table: "IssuedBys",
                newName: "IX_IssuedBys_StaffID");

            migrationBuilder.AlterColumn<int>(
                name: "StaffID",
                table: "Tickets",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<int>(
                name: "Phone",
                table: "Staffs",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tickets",
                table: "Tickets",
                column: "TicketID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Staffs",
                table: "Staffs",
                column: "StaffID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IssuedBys",
                table: "IssuedBys",
                column: "IssuedByID");

            migrationBuilder.CreateTable(
                name: "Mentors",
                columns: table => new
                {
                    MentorID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mentors", x => x.MentorID);
                });

            migrationBuilder.CreateTable(
                name: "Recruiters",
                columns: table => new
                {
                    RecruiterID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RecruiterCounty = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recruiters", x => x.RecruiterID);
                });

            migrationBuilder.CreateTable(
                name: "Userss",
                columns: table => new
                {
                    UserID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    FirstName = table.Column<string>(nullable: true),
                    LastName = table.Column<string>(nullable: true),
                    Phone = table.Column<int>(nullable: false),
                    Email = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Userss", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "Applicants",
                columns: table => new
                {
                    AppID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RecruiterID = table.Column<int>(nullable: false),
                    AppFirstName = table.Column<string>(nullable: true),
                    AppLastName = table.Column<string>(nullable: true),
                    AppAddress = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicants", x => x.AppID);
                    table.ForeignKey(
                        name: "FK_Applicants_Recruiters_RecruiterID",
                        column: x => x.RecruiterID,
                        principalTable: "Recruiters",
                        principalColumn: "RecruiterID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdmittedBys",
                columns: table => new
                {
                    AdmittedByID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RecruiterID = table.Column<int>(nullable: true),
                    ApplicantID = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmittedBys", x => x.AdmittedByID);
                    table.ForeignKey(
                        name: "FK_AdmittedBys_Applicants_ApplicantID",
                        column: x => x.ApplicantID,
                        principalTable: "Applicants",
                        principalColumn: "AppID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdmittedBys_Recruiters_RecruiterID",
                        column: x => x.RecruiterID,
                        principalTable: "Recruiters",
                        principalColumn: "RecruiterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdmittedBys_ApplicantID",
                table: "AdmittedBys",
                column: "ApplicantID");

            migrationBuilder.CreateIndex(
                name: "IX_AdmittedBys_RecruiterID",
                table: "AdmittedBys",
                column: "RecruiterID");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_RecruiterID",
                table: "Applicants",
                column: "RecruiterID");

            migrationBuilder.AddForeignKey(
                name: "FK_IssuedBys_Staffs_StaffID",
                table: "IssuedBys",
                column: "StaffID",
                principalTable: "Staffs",
                principalColumn: "StaffID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IssuedBys_Tickets_TicketID",
                table: "IssuedBys",
                column: "TicketID",
                principalTable: "Tickets",
                principalColumn: "TicketID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Staffs_StaffID",
                table: "Tickets",
                column: "StaffID",
                principalTable: "Staffs",
                principalColumn: "StaffID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IssuedBys_Staffs_StaffID",
                table: "IssuedBys");

            migrationBuilder.DropForeignKey(
                name: "FK_IssuedBys_Tickets_TicketID",
                table: "IssuedBys");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Staffs_StaffID",
                table: "Tickets");

            migrationBuilder.DropTable(
                name: "AdmittedBys");

            migrationBuilder.DropTable(
                name: "Mentors");

            migrationBuilder.DropTable(
                name: "Userss");

            migrationBuilder.DropTable(
                name: "Applicants");

            migrationBuilder.DropTable(
                name: "Recruiters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tickets",
                table: "Tickets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Staffs",
                table: "Staffs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IssuedBys",
                table: "IssuedBys");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Staffs");

            migrationBuilder.RenameTable(
                name: "Tickets",
                newName: "Ticket");

            migrationBuilder.RenameTable(
                name: "Staffs",
                newName: "Staff");

            migrationBuilder.RenameTable(
                name: "IssuedBys",
                newName: "IssuedBy");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_StaffID",
                table: "Ticket",
                newName: "IX_Ticket_StaffID");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Staff",
                newName: "Lastname");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "Staff",
                newName: "Firstname");

            migrationBuilder.RenameIndex(
                name: "IX_IssuedBys_TicketID",
                table: "IssuedBy",
                newName: "IX_IssuedBy_TicketID");

            migrationBuilder.RenameIndex(
                name: "IX_IssuedBys_StaffID",
                table: "IssuedBy",
                newName: "IX_IssuedBy_StaffID");

            migrationBuilder.AlterColumn<int>(
                name: "StaffID",
                table: "Ticket",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "Ticket",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ticket",
                table: "Ticket",
                column: "TicketID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Staff",
                table: "Staff",
                column: "StaffID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IssuedBy",
                table: "IssuedBy",
                column: "IssuedByID");

            migrationBuilder.AddForeignKey(
                name: "FK_IssuedBy_Staff_StaffID",
                table: "IssuedBy",
                column: "StaffID",
                principalTable: "Staff",
                principalColumn: "StaffID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IssuedBy_Ticket_TicketID",
                table: "IssuedBy",
                column: "TicketID",
                principalTable: "Ticket",
                principalColumn: "TicketID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_Staff_StaffID",
                table: "Ticket",
                column: "StaffID",
                principalTable: "Staff",
                principalColumn: "StaffID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
