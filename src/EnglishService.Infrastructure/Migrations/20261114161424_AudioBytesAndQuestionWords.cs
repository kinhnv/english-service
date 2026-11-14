using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AudioBytesAndQuestionWords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AudioUrl",
                table: "ToeicItems");

            migrationBuilder.AddColumn<byte[]>(
                name: "Audio",
                table: "ToeicItems",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AudioContentType",
                table: "ToeicItems",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ToeicQuestionWords",
                columns: table => new
                {
                    DictionaryWordId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionWords", x => new { x.ToeicQuestionId, x.DictionaryWordId });
                    table.ForeignKey(
                        name: "FK_ToeicQuestionWords_DictionaryWords_DictionaryWordId",
                        column: x => x.DictionaryWordId,
                        principalTable: "DictionaryWords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionWords_ToeicItemQuestions_ToeicQuestionId",
                        column: x => x.ToeicQuestionId,
                        principalTable: "ToeicItemQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionWords_DictionaryWordId",
                table: "ToeicQuestionWords",
                column: "DictionaryWordId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ToeicQuestionWords");

            migrationBuilder.DropColumn(
                name: "Audio",
                table: "ToeicItems");

            migrationBuilder.DropColumn(
                name: "AudioContentType",
                table: "ToeicItems");

            migrationBuilder.AddColumn<string>(
                name: "AudioUrl",
                table: "ToeicItems",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }
    }
}
