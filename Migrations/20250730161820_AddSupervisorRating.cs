using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddSupervisorRating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SupervisorRatings",
                columns: table => new
                {
                    SupervisorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InternId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RatingData = table.Column<DateOnly>(type: "date", nullable: false, computedColumnSql: "CASE WHEN [InternId] IS NOT NULL THEN CAST(GETDATE() AS date) ELSE NULL END")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupervisorRatings", x => new { x.InternId, x.SupervisorId });
                    table.ForeignKey(
                        name: "FK_SupervisorRatings_Interns_InternId",
                        column: x => x.InternId,
                        principalTable: "Interns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SupervisorRatings_Supervisors_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Supervisors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorRatings_SupervisorId",
                table: "SupervisorRatings",
                column: "SupervisorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupervisorRatings");
        }
    }
}
