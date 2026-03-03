using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YogaConnect.Migrations
{
    /// <inheritdoc />
    public partial class ChangeToOneToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Lessons_Lesson_Id",
                table: "Lessons");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_Lesson_Id",
                table: "Lessons",
                column: "Lesson_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Lessons_Lesson_Id",
                table: "Lessons");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_Lesson_Id",
                table: "Lessons",
                column: "Lesson_Id",
                unique: true);
        }
    }
}
