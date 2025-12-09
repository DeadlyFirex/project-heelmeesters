using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project_heelmeesters.Server.Migrations
{
    /// <inheritdoc />
    public partial class GPToPatient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GeneralPracticerId",
                table: "User",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_GeneralPracticerId",
                table: "User",
                column: "GeneralPracticerId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_User_GeneralPracticerId",
                table: "User",
                column: "GeneralPracticerId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_User_GeneralPracticerId",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_GeneralPracticerId",
                table: "User");

            migrationBuilder.DropColumn(
                name: "GeneralPracticerId",
                table: "User");
        }
    }
}
