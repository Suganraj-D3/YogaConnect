using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace YogaConnect.Migrations
{
    /// <inheritdoc />
    public partial class AddLessonContentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Lesson_Id",
                table: "Lessons",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LessonContents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Course_content = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonContents", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_Lesson_Id",
                table: "Lessons",
                column: "Lesson_Id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_LessonContents_Lesson_Id",
                table: "Lessons",
                column: "Lesson_Id",
                principalTable: "LessonContents",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_LessonContents_Lesson_Id",
                table: "Lessons");

            migrationBuilder.DropTable(
                name: "LessonContents");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_Lesson_Id",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "Lesson_Id",
                table: "Lessons");
        }
    }
}
