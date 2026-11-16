using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ToeicQuestionKnowledges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ToeicQuestionKnowledges",
                columns: table => new
                {
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    KnowledgeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionKnowledges", x => new { x.QuestionId, x.KnowledgeId });
                    table.ForeignKey(
                        name: "FK_ToeicQuestionKnowledges_ToeicItemQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "ToeicItemQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ToeicQuestionKnowledges");
        }
    }
}
