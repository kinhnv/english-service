using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ToeicHardLines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ToeicHardLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Line = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ToeicHardLines");
        }
    }
}
