using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WordMarks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ToeicHardLines");

            migrationBuilder.CreateTable(
                name: "WordMarks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    WordId = table.Column<int>(type: "int", nullable: false),
                    Tag = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WordMarks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WordMarks_DictionaryWords_WordId",
                        column: x => x.WordId,
                        principalTable: "DictionaryWords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WordMarks_UserId_WordId_Tag",
                table: "WordMarks",
                columns: new[] { "UserId", "WordId", "Tag" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WordMarks_WordId",
                table: "WordMarks",
                column: "WordId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WordMarks");

            migrationBuilder.CreateTable(
                name: "ToeicHardLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Line = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicHardLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicHardLines_ToeicItems_ItemId",
                        column: x => x.ItemId,
                        principalTable: "ToeicItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicHardLines_ItemId",
                table: "ToeicHardLines",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicHardLines_UserId_ItemId",
                table: "ToeicHardLines",
                columns: new[] { "UserId", "ItemId" });
        }
    }
}
