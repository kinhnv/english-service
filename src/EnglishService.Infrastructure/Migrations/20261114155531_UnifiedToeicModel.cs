using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UnifiedToeicModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // One-way migration (Down throws).
            // 1. New tables of the unified model.
            migrationBuilder.CreateTable(
                name: "ToeicItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Part = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AudioUrl = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Explanation = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicItemKnowledge",
                columns: table => new
                {
                    KnowledgeTopicId = table.Column<int>(type: "int", nullable: false),
                    ToeicItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicItemKnowledge", x => new { x.ToeicItemId, x.KnowledgeTopicId });
                    table.ForeignKey(
                        name: "FK_ToeicItemKnowledge_KnowledgeTopics_KnowledgeTopicId",
                        column: x => x.KnowledgeTopicId,
                        principalTable: "KnowledgeTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicItemKnowledge_ToeicItems_ToeicItemId",
                        column: x => x.ToeicItemId,
                        principalTable: "ToeicItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicItemPassages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToeicItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicItemPassages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicItemPassages_ToeicItems_ToeicItemId",
                        column: x => x.ToeicItemId,
                        principalTable: "ToeicItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicItemQuestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Explanation = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ToeicItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicItemQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicItemQuestions_ToeicItems_ToeicItemId",
                        column: x => x.ToeicItemId,
                        principalTable: "ToeicItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicItemTags",
                columns: table => new
                {
                    TagId = table.Column<int>(type: "int", nullable: false),
                    ToeicItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicItemTags", x => new { x.ToeicItemId, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicItemTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicItemTags_ToeicItems_ToeicItemId",
                        column: x => x.ToeicItemId,
                        principalTable: "ToeicItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicItemKnowledge_KnowledgeTopicId",
                table: "ToeicItemKnowledge",
                column: "KnowledgeTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicItemPassages_ToeicItemId",
                table: "ToeicItemPassages",
                column: "ToeicItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicItemQuestions_ToeicItemId",
                table: "ToeicItemQuestions",
                column: "ToeicItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicItems_Part_IdempotencyKey",
                table: "ToeicItems",
                columns: new[] { "Part", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicItemTags_TagId",
                table: "ToeicItemTags",
                column: "TagId");

            migrationBuilder.CreateTable(
                name: "ToeicItemAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    ToeicQuestionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicItemAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicItemAnswers_ToeicItemQuestions_ToeicQuestionId",
                        column: x => x.ToeicQuestionId,
                        principalTable: "ToeicItemQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicItemAnswers_ToeicQuestionId",
                table: "ToeicItemAnswers",
                column: "ToeicQuestionId");

            // 2. Old per-part tables, learner tables, user replica (no data to keep at the time of this migration).
            migrationBuilder.DropTable(name: "ToeicAnswers");
            migrationBuilder.DropTable(name: "DictionaryQuizSessionAnswers");
            migrationBuilder.DropTable(name: "Part1ToeicSessionAnswers");
            migrationBuilder.DropTable(name: "Part2QuizSessionAnswers");
            migrationBuilder.DropTable(name: "Part3QuizSessionAnswers");
            migrationBuilder.DropTable(name: "Part4QuizSessionAnswers");
            migrationBuilder.DropTable(name: "Part6QuizSessionAnswers");
            migrationBuilder.DropTable(name: "Part7QuizSessionAnswers");
            migrationBuilder.DropTable(name: "ToeicPart1Knowledge");
            migrationBuilder.DropTable(name: "ToeicPart2Knowledge");
            migrationBuilder.DropTable(name: "ToeicPart3Knowledge");
            migrationBuilder.DropTable(name: "ToeicPart3Tag");
            migrationBuilder.DropTable(name: "ToeicPart4Knowledge");
            migrationBuilder.DropTable(name: "ToeicPart4Tag");
            migrationBuilder.DropTable(name: "ToeicPart6Knowledge");
            migrationBuilder.DropTable(name: "ToeicPart6Tag");
            migrationBuilder.DropTable(name: "ToeicPart7Knowledge");
            migrationBuilder.DropTable(name: "ToeicPart7Tag");
            migrationBuilder.DropTable(name: "ToeicPassagePart7s");
            migrationBuilder.DropTable(name: "ToeicQuestionPart1Tag");
            migrationBuilder.DropTable(name: "ToeicQuestionPart2Tag");
            migrationBuilder.DropTable(name: "ToeicQuestionPart5Knowledge");
            migrationBuilder.DropTable(name: "ToeicQuestionPart5Tag");
            migrationBuilder.DropTable(name: "ToeicSessionAnswers");
            migrationBuilder.DropTable(name: "ToeicSessionTag");
            migrationBuilder.DropTable(name: "UserDictionaryWordScores");
            migrationBuilder.DropTable(name: "UserToeicPart1QuestionScores");
            migrationBuilder.DropTable(name: "UserToeicPart2QuestionScores");
            migrationBuilder.DropTable(name: "UserToeicPart3QuestionScores");
            migrationBuilder.DropTable(name: "UserToeicPart4QuestionScores");
            migrationBuilder.DropTable(name: "UserToeicPart6QuestionScores");
            migrationBuilder.DropTable(name: "UserToeicPart7QuestionScores");
            migrationBuilder.DropTable(name: "UserToeicQuestionScores");
            migrationBuilder.DropTable(name: "DictionaryQuizSessions");
            migrationBuilder.DropTable(name: "ToeicPart1Answers");
            migrationBuilder.DropTable(name: "ToeicPart2Answers");
            migrationBuilder.DropTable(name: "ToeicPart3Answers");
            migrationBuilder.DropTable(name: "ToeicPart4Answers");
            migrationBuilder.DropTable(name: "ToeicPart6Answers");
            migrationBuilder.DropTable(name: "ToeicPart7Answers");
            migrationBuilder.DropTable(name: "ToeicSessions");
            migrationBuilder.DropTable(name: "ToeicQuestionPart5s");
            migrationBuilder.DropTable(name: "ToeicQuestionPart1s");
            migrationBuilder.DropTable(name: "ToeicQuestionPart2s");
            migrationBuilder.DropTable(name: "ToeicQuestionPart3s");
            migrationBuilder.DropTable(name: "ToeicQuestionPart4s");
            migrationBuilder.DropTable(name: "ToeicQuestionPart6s");
            migrationBuilder.DropTable(name: "ToeicQuestionPart7s");
            migrationBuilder.DropTable(name: "Users");
            migrationBuilder.DropTable(name: "ToeicConversationPart3s");
            migrationBuilder.DropTable(name: "ToeicTalkPart4s");
            migrationBuilder.DropTable(name: "ToeicPassagePart6s");
            migrationBuilder.DropTable(name: "ToeicPassageSetPart7s");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("UnifiedToeicModel is one-way: restore the database backup taken before it.");
        }
    }
}
