using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DictionaryWords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Word = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WordType = table.Column<int>(type: "int", nullable: false),
                    Pronunciation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VietnameseMeaning = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RootWordId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictionaryWords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DictionaryWords_DictionaryWords_RootWordId",
                        column: x => x.RootWordId,
                        principalTable: "DictionaryWords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "KnowledgeTopics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KnowledgeTopics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicConversationPart3s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    AudioUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ConversationText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicConversationPart3s", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPassagePart6s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    PassageTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PassageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPassagePart6s", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPassageSetPart7s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    PassageCount = table.Column<int>(type: "int", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPassageSetPart7s", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart1s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AudioUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart1s", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart2s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    AudioUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart2s", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart5s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart5s", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicTalkPart4s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    AudioUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TalkText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicTalkPart4s", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    FirebaseUid = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DictionaryWordTags",
                columns: table => new
                {
                    DictionaryWordId = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictionaryWordTags", x => new { x.DictionaryWordId, x.TagId });
                    table.ForeignKey(
                        name: "FK_DictionaryWordTags_DictionaryWords_DictionaryWordId",
                        column: x => x.DictionaryWordId,
                        principalTable: "DictionaryWords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DictionaryWordTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart3Knowledge",
                columns: table => new
                {
                    ToeicConversationPart3Id = table.Column<int>(type: "int", nullable: false),
                    KnowledgeTopicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart3Knowledge", x => new { x.ToeicConversationPart3Id, x.KnowledgeTopicId });
                    table.ForeignKey(
                        name: "FK_ToeicPart3Knowledge_KnowledgeTopics_KnowledgeTopicId",
                        column: x => x.KnowledgeTopicId,
                        principalTable: "KnowledgeTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart3Knowledge_ToeicConversationPart3s_ToeicConversationPart3Id",
                        column: x => x.ToeicConversationPart3Id,
                        principalTable: "ToeicConversationPart3s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart3Tag",
                columns: table => new
                {
                    ToeicConversationPart3Id = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart3Tag", x => new { x.ToeicConversationPart3Id, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicPart3Tag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart3Tag_ToeicConversationPart3s_ToeicConversationPart3Id",
                        column: x => x.ToeicConversationPart3Id,
                        principalTable: "ToeicConversationPart3s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart3s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicConversationPart3Id = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart3s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart3s_ToeicConversationPart3s_ToeicConversationPart3Id",
                        column: x => x.ToeicConversationPart3Id,
                        principalTable: "ToeicConversationPart3s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart6Knowledge",
                columns: table => new
                {
                    ToeicPassagePart6Id = table.Column<int>(type: "int", nullable: false),
                    KnowledgeTopicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart6Knowledge", x => new { x.ToeicPassagePart6Id, x.KnowledgeTopicId });
                    table.ForeignKey(
                        name: "FK_ToeicPart6Knowledge_KnowledgeTopics_KnowledgeTopicId",
                        column: x => x.KnowledgeTopicId,
                        principalTable: "KnowledgeTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart6Knowledge_ToeicPassagePart6s_ToeicPassagePart6Id",
                        column: x => x.ToeicPassagePart6Id,
                        principalTable: "ToeicPassagePart6s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart6Tag",
                columns: table => new
                {
                    ToeicPassagePart6Id = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart6Tag", x => new { x.ToeicPassagePart6Id, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicPart6Tag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart6Tag_ToeicPassagePart6s_ToeicPassagePart6Id",
                        column: x => x.ToeicPassagePart6Id,
                        principalTable: "ToeicPassagePart6s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart6s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicPassagePart6Id = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart6s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart6s_ToeicPassagePart6s_ToeicPassagePart6Id",
                        column: x => x.ToeicPassagePart6Id,
                        principalTable: "ToeicPassagePart6s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart7Knowledge",
                columns: table => new
                {
                    ToeicPassageSetPart7Id = table.Column<int>(type: "int", nullable: false),
                    KnowledgeTopicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart7Knowledge", x => new { x.ToeicPassageSetPart7Id, x.KnowledgeTopicId });
                    table.ForeignKey(
                        name: "FK_ToeicPart7Knowledge_KnowledgeTopics_KnowledgeTopicId",
                        column: x => x.KnowledgeTopicId,
                        principalTable: "KnowledgeTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart7Knowledge_ToeicPassageSetPart7s_ToeicPassageSetPart7Id",
                        column: x => x.ToeicPassageSetPart7Id,
                        principalTable: "ToeicPassageSetPart7s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart7Tag",
                columns: table => new
                {
                    ToeicPassageSetPart7Id = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart7Tag", x => new { x.ToeicPassageSetPart7Id, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicPart7Tag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart7Tag_ToeicPassageSetPart7s_ToeicPassageSetPart7Id",
                        column: x => x.ToeicPassageSetPart7Id,
                        principalTable: "ToeicPassageSetPart7s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPassagePart7s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicPassageSetPart7Id = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    PassageType = table.Column<int>(type: "int", nullable: false),
                    PassageTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PassageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPassagePart7s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicPassagePart7s_ToeicPassageSetPart7s_ToeicPassageSetPart7Id",
                        column: x => x.ToeicPassageSetPart7Id,
                        principalTable: "ToeicPassageSetPart7s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart7s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicPassageSetPart7Id = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart7s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart7s_ToeicPassageSetPart7s_ToeicPassageSetPart7Id",
                        column: x => x.ToeicPassageSetPart7Id,
                        principalTable: "ToeicPassageSetPart7s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart1Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart1Id = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart1Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicPart1Answers_ToeicQuestionPart1s_ToeicQuestionPart1Id",
                        column: x => x.ToeicQuestionPart1Id,
                        principalTable: "ToeicQuestionPart1s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart1Knowledge",
                columns: table => new
                {
                    ToeicQuestionPart1Id = table.Column<int>(type: "int", nullable: false),
                    KnowledgeTopicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart1Knowledge", x => new { x.ToeicQuestionPart1Id, x.KnowledgeTopicId });
                    table.ForeignKey(
                        name: "FK_ToeicPart1Knowledge_KnowledgeTopics_KnowledgeTopicId",
                        column: x => x.KnowledgeTopicId,
                        principalTable: "KnowledgeTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart1Knowledge_ToeicQuestionPart1s_ToeicQuestionPart1Id",
                        column: x => x.ToeicQuestionPart1Id,
                        principalTable: "ToeicQuestionPart1s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart1Tag",
                columns: table => new
                {
                    ToeicQuestionPart1Id = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart1Tag", x => new { x.ToeicQuestionPart1Id, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart1Tag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart1Tag_ToeicQuestionPart1s_ToeicQuestionPart1Id",
                        column: x => x.ToeicQuestionPart1Id,
                        principalTable: "ToeicQuestionPart1s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart2Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart2Id = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart2Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicPart2Answers_ToeicQuestionPart2s_ToeicQuestionPart2Id",
                        column: x => x.ToeicQuestionPart2Id,
                        principalTable: "ToeicQuestionPart2s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart2Knowledge",
                columns: table => new
                {
                    ToeicQuestionPart2Id = table.Column<int>(type: "int", nullable: false),
                    KnowledgeTopicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart2Knowledge", x => new { x.ToeicQuestionPart2Id, x.KnowledgeTopicId });
                    table.ForeignKey(
                        name: "FK_ToeicPart2Knowledge_KnowledgeTopics_KnowledgeTopicId",
                        column: x => x.KnowledgeTopicId,
                        principalTable: "KnowledgeTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart2Knowledge_ToeicQuestionPart2s_ToeicQuestionPart2Id",
                        column: x => x.ToeicQuestionPart2Id,
                        principalTable: "ToeicQuestionPart2s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart2Tag",
                columns: table => new
                {
                    ToeicQuestionPart2Id = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart2Tag", x => new { x.ToeicQuestionPart2Id, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart2Tag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart2Tag_ToeicQuestionPart2s_ToeicQuestionPart2Id",
                        column: x => x.ToeicQuestionPart2Id,
                        principalTable: "ToeicQuestionPart2s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart5Id = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicAnswers_ToeicQuestionPart5s_ToeicQuestionPart5Id",
                        column: x => x.ToeicQuestionPart5Id,
                        principalTable: "ToeicQuestionPart5s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart5Knowledge",
                columns: table => new
                {
                    ToeicQuestionPart5Id = table.Column<int>(type: "int", nullable: false),
                    KnowledgeTopicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart5Knowledge", x => new { x.ToeicQuestionPart5Id, x.KnowledgeTopicId });
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart5Knowledge_KnowledgeTopics_KnowledgeTopicId",
                        column: x => x.KnowledgeTopicId,
                        principalTable: "KnowledgeTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart5Knowledge_ToeicQuestionPart5s_ToeicQuestionPart5Id",
                        column: x => x.ToeicQuestionPart5Id,
                        principalTable: "ToeicQuestionPart5s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart5Tag",
                columns: table => new
                {
                    ToeicQuestionPart5Id = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart5Tag", x => new { x.ToeicQuestionPart5Id, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart5Tag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart5Tag_ToeicQuestionPart5s_ToeicQuestionPart5Id",
                        column: x => x.ToeicQuestionPart5Id,
                        principalTable: "ToeicQuestionPart5s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart4Knowledge",
                columns: table => new
                {
                    ToeicTalkPart4Id = table.Column<int>(type: "int", nullable: false),
                    KnowledgeTopicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart4Knowledge", x => new { x.ToeicTalkPart4Id, x.KnowledgeTopicId });
                    table.ForeignKey(
                        name: "FK_ToeicPart4Knowledge_KnowledgeTopics_KnowledgeTopicId",
                        column: x => x.KnowledgeTopicId,
                        principalTable: "KnowledgeTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart4Knowledge_ToeicTalkPart4s_ToeicTalkPart4Id",
                        column: x => x.ToeicTalkPart4Id,
                        principalTable: "ToeicTalkPart4s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart4Tag",
                columns: table => new
                {
                    ToeicTalkPart4Id = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart4Tag", x => new { x.ToeicTalkPart4Id, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicPart4Tag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicPart4Tag_ToeicTalkPart4s_ToeicTalkPart4Id",
                        column: x => x.ToeicTalkPart4Id,
                        principalTable: "ToeicTalkPart4s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionPart4s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicTalkPart4Id = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionPart4s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionPart4s_ToeicTalkPart4s_ToeicTalkPart4Id",
                        column: x => x.ToeicTalkPart4Id,
                        principalTable: "ToeicTalkPart4s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DictionaryQuizSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalQuestions = table.Column<int>(type: "int", nullable: false),
                    CorrectCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictionaryQuizSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DictionaryQuizSessions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalQuestions = table.Column<int>(type: "int", nullable: false),
                    CorrectCount = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Part = table.Column<int>(type: "int", nullable: false, defaultValueSql: "5")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicSessions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserDictionaryWordScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DictionaryWordId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDictionaryWordScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDictionaryWordScores_DictionaryWords_DictionaryWordId",
                        column: x => x.DictionaryWordId,
                        principalTable: "DictionaryWords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserDictionaryWordScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToeicPart1QuestionScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart1Id = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToeicPart1QuestionScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserToeicPart1QuestionScores_ToeicQuestionPart1s_ToeicQuestionPart1Id",
                        column: x => x.ToeicQuestionPart1Id,
                        principalTable: "ToeicQuestionPart1s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserToeicPart1QuestionScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToeicPart2QuestionScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart2Id = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToeicPart2QuestionScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserToeicPart2QuestionScores_ToeicQuestionPart2s_ToeicQuestionPart2Id",
                        column: x => x.ToeicQuestionPart2Id,
                        principalTable: "ToeicQuestionPart2s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserToeicPart2QuestionScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToeicQuestionScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart5Id = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToeicQuestionScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserToeicQuestionScores_ToeicQuestionPart5s_ToeicQuestionPart5Id",
                        column: x => x.ToeicQuestionPart5Id,
                        principalTable: "ToeicQuestionPart5s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserToeicQuestionScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart3Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart3Id = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart3Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicPart3Answers_ToeicQuestionPart3s_ToeicQuestionPart3Id",
                        column: x => x.ToeicQuestionPart3Id,
                        principalTable: "ToeicQuestionPart3s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToeicPart3QuestionScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart3Id = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToeicPart3QuestionScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserToeicPart3QuestionScores_ToeicQuestionPart3s_ToeicQuestionPart3Id",
                        column: x => x.ToeicQuestionPart3Id,
                        principalTable: "ToeicQuestionPart3s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserToeicPart3QuestionScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart6Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart6Id = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart6Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicPart6Answers_ToeicQuestionPart6s_ToeicQuestionPart6Id",
                        column: x => x.ToeicQuestionPart6Id,
                        principalTable: "ToeicQuestionPart6s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToeicPart6QuestionScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart6Id = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToeicPart6QuestionScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserToeicPart6QuestionScores_ToeicQuestionPart6s_ToeicQuestionPart6Id",
                        column: x => x.ToeicQuestionPart6Id,
                        principalTable: "ToeicQuestionPart6s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserToeicPart6QuestionScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart7Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart7Id = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart7Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicPart7Answers_ToeicQuestionPart7s_ToeicQuestionPart7Id",
                        column: x => x.ToeicQuestionPart7Id,
                        principalTable: "ToeicQuestionPart7s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToeicPart7QuestionScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart7Id = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToeicPart7QuestionScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserToeicPart7QuestionScores_ToeicQuestionPart7s_ToeicQuestionPart7Id",
                        column: x => x.ToeicQuestionPart7Id,
                        principalTable: "ToeicQuestionPart7s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserToeicPart7QuestionScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPart4Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart4Id = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPart4Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicPart4Answers_ToeicQuestionPart4s_ToeicQuestionPart4Id",
                        column: x => x.ToeicQuestionPart4Id,
                        principalTable: "ToeicQuestionPart4s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToeicPart4QuestionScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart4Id = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToeicPart4QuestionScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserToeicPart4QuestionScores_ToeicQuestionPart4s_ToeicQuestionPart4Id",
                        column: x => x.ToeicQuestionPart4Id,
                        principalTable: "ToeicQuestionPart4s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserToeicPart4QuestionScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DictionaryQuizSessionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DictionaryQuizSessionId = table.Column<int>(type: "int", nullable: false),
                    DictionaryWordId = table.Column<int>(type: "int", nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DictionaryQuizSessionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DictionaryQuizSessionAnswers_DictionaryQuizSessions_DictionaryQuizSessionId",
                        column: x => x.DictionaryQuizSessionId,
                        principalTable: "DictionaryQuizSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DictionaryQuizSessionAnswers_DictionaryWords_DictionaryWordId",
                        column: x => x.DictionaryWordId,
                        principalTable: "DictionaryWords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Part1ToeicSessionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToeicSessionId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart1Id = table.Column<int>(type: "int", nullable: false),
                    SelectedAnswerId = table.Column<int>(type: "int", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Part1ToeicSessionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Part1ToeicSessionAnswers_ToeicPart1Answers_SelectedAnswerId",
                        column: x => x.SelectedAnswerId,
                        principalTable: "ToeicPart1Answers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Part1ToeicSessionAnswers_ToeicQuestionPart1s_ToeicQuestionPart1Id",
                        column: x => x.ToeicQuestionPart1Id,
                        principalTable: "ToeicQuestionPart1s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Part1ToeicSessionAnswers_ToeicSessions_ToeicSessionId",
                        column: x => x.ToeicSessionId,
                        principalTable: "ToeicSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Part2QuizSessionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToeicSessionId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart2Id = table.Column<int>(type: "int", nullable: false),
                    SelectedAnswerId = table.Column<int>(type: "int", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Part2QuizSessionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Part2QuizSessionAnswers_ToeicPart2Answers_SelectedAnswerId",
                        column: x => x.SelectedAnswerId,
                        principalTable: "ToeicPart2Answers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Part2QuizSessionAnswers_ToeicQuestionPart2s_ToeicQuestionPart2Id",
                        column: x => x.ToeicQuestionPart2Id,
                        principalTable: "ToeicQuestionPart2s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Part2QuizSessionAnswers_ToeicSessions_ToeicSessionId",
                        column: x => x.ToeicSessionId,
                        principalTable: "ToeicSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicSessionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToeicSessionId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart5Id = table.Column<int>(type: "int", nullable: false),
                    SelectedAnswerId = table.Column<int>(type: "int", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicSessionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicSessionAnswers_ToeicQuestionPart5s_ToeicQuestionPart5Id",
                        column: x => x.ToeicQuestionPart5Id,
                        principalTable: "ToeicQuestionPart5s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicSessionAnswers_ToeicSessions_ToeicSessionId",
                        column: x => x.ToeicSessionId,
                        principalTable: "ToeicSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicSessionTag",
                columns: table => new
                {
                    ToeicSessionId = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicSessionTag", x => new { x.ToeicSessionId, x.TagId });
                    table.ForeignKey(
                        name: "FK_ToeicSessionTag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToeicSessionTag_ToeicSessions_ToeicSessionId",
                        column: x => x.ToeicSessionId,
                        principalTable: "ToeicSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Part3QuizSessionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToeicSessionId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart3Id = table.Column<int>(type: "int", nullable: false),
                    SelectedAnswerId = table.Column<int>(type: "int", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Part3QuizSessionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Part3QuizSessionAnswers_ToeicPart3Answers_SelectedAnswerId",
                        column: x => x.SelectedAnswerId,
                        principalTable: "ToeicPart3Answers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Part3QuizSessionAnswers_ToeicQuestionPart3s_ToeicQuestionPart3Id",
                        column: x => x.ToeicQuestionPart3Id,
                        principalTable: "ToeicQuestionPart3s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Part3QuizSessionAnswers_ToeicSessions_ToeicSessionId",
                        column: x => x.ToeicSessionId,
                        principalTable: "ToeicSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Part6QuizSessionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToeicSessionId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart6Id = table.Column<int>(type: "int", nullable: false),
                    SelectedAnswerId = table.Column<int>(type: "int", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Part6QuizSessionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Part6QuizSessionAnswers_ToeicPart6Answers_SelectedAnswerId",
                        column: x => x.SelectedAnswerId,
                        principalTable: "ToeicPart6Answers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Part6QuizSessionAnswers_ToeicQuestionPart6s_ToeicQuestionPart6Id",
                        column: x => x.ToeicQuestionPart6Id,
                        principalTable: "ToeicQuestionPart6s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Part6QuizSessionAnswers_ToeicSessions_ToeicSessionId",
                        column: x => x.ToeicSessionId,
                        principalTable: "ToeicSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Part7QuizSessionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToeicSessionId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart7Id = table.Column<int>(type: "int", nullable: false),
                    SelectedAnswerId = table.Column<int>(type: "int", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Part7QuizSessionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Part7QuizSessionAnswers_ToeicPart7Answers_SelectedAnswerId",
                        column: x => x.SelectedAnswerId,
                        principalTable: "ToeicPart7Answers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Part7QuizSessionAnswers_ToeicQuestionPart7s_ToeicQuestionPart7Id",
                        column: x => x.ToeicQuestionPart7Id,
                        principalTable: "ToeicQuestionPart7s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Part7QuizSessionAnswers_ToeicSessions_ToeicSessionId",
                        column: x => x.ToeicSessionId,
                        principalTable: "ToeicSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Part4QuizSessionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToeicSessionId = table.Column<int>(type: "int", nullable: false),
                    ToeicQuestionPart4Id = table.Column<int>(type: "int", nullable: false),
                    SelectedAnswerId = table.Column<int>(type: "int", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Part4QuizSessionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Part4QuizSessionAnswers_ToeicPart4Answers_SelectedAnswerId",
                        column: x => x.SelectedAnswerId,
                        principalTable: "ToeicPart4Answers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Part4QuizSessionAnswers_ToeicQuestionPart4s_ToeicQuestionPart4Id",
                        column: x => x.ToeicQuestionPart4Id,
                        principalTable: "ToeicQuestionPart4s",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Part4QuizSessionAnswers_ToeicSessions_ToeicSessionId",
                        column: x => x.ToeicSessionId,
                        principalTable: "ToeicSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryQuizSessionAnswers_DictionaryQuizSessionId",
                table: "DictionaryQuizSessionAnswers",
                column: "DictionaryQuizSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryQuizSessionAnswers_DictionaryWordId",
                table: "DictionaryQuizSessionAnswers",
                column: "DictionaryWordId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryQuizSessions_StartedAt",
                table: "DictionaryQuizSessions",
                column: "StartedAt",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryQuizSessions_UserId",
                table: "DictionaryQuizSessions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryWords_RootWordId",
                table: "DictionaryWords",
                column: "RootWordId");

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryWords_Word_WordType",
                table: "DictionaryWords",
                columns: new[] { "Word", "WordType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryWordTags_TagId",
                table: "DictionaryWordTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_Part1ToeicSessionAnswers_SelectedAnswerId",
                table: "Part1ToeicSessionAnswers",
                column: "SelectedAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_Part1ToeicSessionAnswers_ToeicQuestionPart1Id",
                table: "Part1ToeicSessionAnswers",
                column: "ToeicQuestionPart1Id");

            migrationBuilder.CreateIndex(
                name: "IX_Part1ToeicSessionAnswers_ToeicSessionId",
                table: "Part1ToeicSessionAnswers",
                column: "ToeicSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Part2QuizSessionAnswers_SelectedAnswerId",
                table: "Part2QuizSessionAnswers",
                column: "SelectedAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_Part2QuizSessionAnswers_ToeicQuestionPart2Id",
                table: "Part2QuizSessionAnswers",
                column: "ToeicQuestionPart2Id");

            migrationBuilder.CreateIndex(
                name: "IX_Part2QuizSessionAnswers_ToeicSessionId",
                table: "Part2QuizSessionAnswers",
                column: "ToeicSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Part3QuizSessionAnswers_SelectedAnswerId",
                table: "Part3QuizSessionAnswers",
                column: "SelectedAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_Part3QuizSessionAnswers_ToeicQuestionPart3Id",
                table: "Part3QuizSessionAnswers",
                column: "ToeicQuestionPart3Id");

            migrationBuilder.CreateIndex(
                name: "IX_Part3QuizSessionAnswers_ToeicSessionId",
                table: "Part3QuizSessionAnswers",
                column: "ToeicSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Part4QuizSessionAnswers_SelectedAnswerId",
                table: "Part4QuizSessionAnswers",
                column: "SelectedAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_Part4QuizSessionAnswers_ToeicQuestionPart4Id",
                table: "Part4QuizSessionAnswers",
                column: "ToeicQuestionPart4Id");

            migrationBuilder.CreateIndex(
                name: "IX_Part4QuizSessionAnswers_ToeicSessionId",
                table: "Part4QuizSessionAnswers",
                column: "ToeicSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Part6QuizSessionAnswers_SelectedAnswerId",
                table: "Part6QuizSessionAnswers",
                column: "SelectedAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_Part6QuizSessionAnswers_ToeicQuestionPart6Id",
                table: "Part6QuizSessionAnswers",
                column: "ToeicQuestionPart6Id");

            migrationBuilder.CreateIndex(
                name: "IX_Part6QuizSessionAnswers_ToeicSessionId",
                table: "Part6QuizSessionAnswers",
                column: "ToeicSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Part7QuizSessionAnswers_SelectedAnswerId",
                table: "Part7QuizSessionAnswers",
                column: "SelectedAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_Part7QuizSessionAnswers_ToeicQuestionPart7Id",
                table: "Part7QuizSessionAnswers",
                column: "ToeicQuestionPart7Id");

            migrationBuilder.CreateIndex(
                name: "IX_Part7QuizSessionAnswers_ToeicSessionId",
                table: "Part7QuizSessionAnswers",
                column: "ToeicSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Name",
                table: "Tags",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicAnswers_ToeicQuestionPart5Id",
                table: "ToeicAnswers",
                column: "ToeicQuestionPart5Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicConversationPart3s_IdempotencyKey",
                table: "ToeicConversationPart3s",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart1Answers_ToeicQuestionPart1Id",
                table: "ToeicPart1Answers",
                column: "ToeicQuestionPart1Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart1Knowledge_KnowledgeTopicId",
                table: "ToeicPart1Knowledge",
                column: "KnowledgeTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart2Answers_ToeicQuestionPart2Id",
                table: "ToeicPart2Answers",
                column: "ToeicQuestionPart2Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart2Knowledge_KnowledgeTopicId",
                table: "ToeicPart2Knowledge",
                column: "KnowledgeTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart3Answers_ToeicQuestionPart3Id",
                table: "ToeicPart3Answers",
                column: "ToeicQuestionPart3Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart3Knowledge_KnowledgeTopicId",
                table: "ToeicPart3Knowledge",
                column: "KnowledgeTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart3Tag_TagId",
                table: "ToeicPart3Tag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart4Answers_ToeicQuestionPart4Id",
                table: "ToeicPart4Answers",
                column: "ToeicQuestionPart4Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart4Knowledge_KnowledgeTopicId",
                table: "ToeicPart4Knowledge",
                column: "KnowledgeTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart4Tag_TagId",
                table: "ToeicPart4Tag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart6Answers_ToeicQuestionPart6Id",
                table: "ToeicPart6Answers",
                column: "ToeicQuestionPart6Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart6Knowledge_KnowledgeTopicId",
                table: "ToeicPart6Knowledge",
                column: "KnowledgeTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart6Tag_TagId",
                table: "ToeicPart6Tag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart7Answers_ToeicQuestionPart7Id",
                table: "ToeicPart7Answers",
                column: "ToeicQuestionPart7Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart7Knowledge_KnowledgeTopicId",
                table: "ToeicPart7Knowledge",
                column: "KnowledgeTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPart7Tag_TagId",
                table: "ToeicPart7Tag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPassagePart6s_IdempotencyKey",
                table: "ToeicPassagePart6s",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPassagePart7s_ToeicPassageSetPart7Id",
                table: "ToeicPassagePart7s",
                column: "ToeicPassageSetPart7Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicPassageSetPart7s_IdempotencyKey",
                table: "ToeicPassageSetPart7s",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart1s_IdempotencyKey",
                table: "ToeicQuestionPart1s",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart1Tag_TagId",
                table: "ToeicQuestionPart1Tag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart2s_IdempotencyKey",
                table: "ToeicQuestionPart2s",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart2Tag_TagId",
                table: "ToeicQuestionPart2Tag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart3s_ToeicConversationPart3Id",
                table: "ToeicQuestionPart3s",
                column: "ToeicConversationPart3Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart4s_ToeicTalkPart4Id",
                table: "ToeicQuestionPart4s",
                column: "ToeicTalkPart4Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart5Knowledge_KnowledgeTopicId",
                table: "ToeicQuestionPart5Knowledge",
                column: "KnowledgeTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart5s_IdempotencyKey",
                table: "ToeicQuestionPart5s",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart5Tag_TagId",
                table: "ToeicQuestionPart5Tag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart6s_ToeicPassagePart6Id",
                table: "ToeicQuestionPart6s",
                column: "ToeicPassagePart6Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionPart7s_ToeicPassageSetPart7Id",
                table: "ToeicQuestionPart7s",
                column: "ToeicPassageSetPart7Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicSessionAnswers_ToeicQuestionPart5Id",
                table: "ToeicSessionAnswers",
                column: "ToeicQuestionPart5Id");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicSessionAnswers_ToeicSessionId",
                table: "ToeicSessionAnswers",
                column: "ToeicSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicSessions_UserId",
                table: "ToeicSessions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicSessionTag_TagId",
                table: "ToeicSessionTag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicTalkPart4s_IdempotencyKey",
                table: "ToeicTalkPart4s",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserDictionaryWordScores_DictionaryWordId",
                table: "UserDictionaryWordScores",
                column: "DictionaryWordId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDictionaryWordScores_UserId_DictionaryWordId",
                table: "UserDictionaryWordScores",
                columns: new[] { "UserId", "DictionaryWordId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_FirebaseUid",
                table: "Users",
                column: "FirebaseUid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart1QuestionScores_ToeicQuestionPart1Id",
                table: "UserToeicPart1QuestionScores",
                column: "ToeicQuestionPart1Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart1QuestionScores_UserId_ToeicQuestionPart1Id",
                table: "UserToeicPart1QuestionScores",
                columns: new[] { "UserId", "ToeicQuestionPart1Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart2QuestionScores_ToeicQuestionPart2Id",
                table: "UserToeicPart2QuestionScores",
                column: "ToeicQuestionPart2Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart2QuestionScores_UserId_ToeicQuestionPart2Id",
                table: "UserToeicPart2QuestionScores",
                columns: new[] { "UserId", "ToeicQuestionPart2Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart3QuestionScores_ToeicQuestionPart3Id",
                table: "UserToeicPart3QuestionScores",
                column: "ToeicQuestionPart3Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart3QuestionScores_UserId_ToeicQuestionPart3Id",
                table: "UserToeicPart3QuestionScores",
                columns: new[] { "UserId", "ToeicQuestionPart3Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart4QuestionScores_ToeicQuestionPart4Id",
                table: "UserToeicPart4QuestionScores",
                column: "ToeicQuestionPart4Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart4QuestionScores_UserId_ToeicQuestionPart4Id",
                table: "UserToeicPart4QuestionScores",
                columns: new[] { "UserId", "ToeicQuestionPart4Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart6QuestionScores_ToeicQuestionPart6Id",
                table: "UserToeicPart6QuestionScores",
                column: "ToeicQuestionPart6Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart6QuestionScores_UserId_ToeicQuestionPart6Id",
                table: "UserToeicPart6QuestionScores",
                columns: new[] { "UserId", "ToeicQuestionPart6Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart7QuestionScores_ToeicQuestionPart7Id",
                table: "UserToeicPart7QuestionScores",
                column: "ToeicQuestionPart7Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicPart7QuestionScores_UserId_ToeicQuestionPart7Id",
                table: "UserToeicPart7QuestionScores",
                columns: new[] { "UserId", "ToeicQuestionPart7Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicQuestionScores_ToeicQuestionPart5Id",
                table: "UserToeicQuestionScores",
                column: "ToeicQuestionPart5Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserToeicQuestionScores_UserId_ToeicQuestionPart5Id",
                table: "UserToeicQuestionScores",
                columns: new[] { "UserId", "ToeicQuestionPart5Id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DictionaryQuizSessionAnswers");

            migrationBuilder.DropTable(
                name: "DictionaryWordTags");

            migrationBuilder.DropTable(
                name: "Part1ToeicSessionAnswers");

            migrationBuilder.DropTable(
                name: "Part2QuizSessionAnswers");

            migrationBuilder.DropTable(
                name: "Part3QuizSessionAnswers");

            migrationBuilder.DropTable(
                name: "Part4QuizSessionAnswers");

            migrationBuilder.DropTable(
                name: "Part6QuizSessionAnswers");

            migrationBuilder.DropTable(
                name: "Part7QuizSessionAnswers");

            migrationBuilder.DropTable(
                name: "ToeicAnswers");

            migrationBuilder.DropTable(
                name: "ToeicPart1Knowledge");

            migrationBuilder.DropTable(
                name: "ToeicPart2Knowledge");

            migrationBuilder.DropTable(
                name: "ToeicPart3Knowledge");

            migrationBuilder.DropTable(
                name: "ToeicPart3Tag");

            migrationBuilder.DropTable(
                name: "ToeicPart4Knowledge");

            migrationBuilder.DropTable(
                name: "ToeicPart4Tag");

            migrationBuilder.DropTable(
                name: "ToeicPart6Knowledge");

            migrationBuilder.DropTable(
                name: "ToeicPart6Tag");

            migrationBuilder.DropTable(
                name: "ToeicPart7Knowledge");

            migrationBuilder.DropTable(
                name: "ToeicPart7Tag");

            migrationBuilder.DropTable(
                name: "ToeicPassagePart7s");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart1Tag");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart2Tag");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart5Knowledge");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart5Tag");

            migrationBuilder.DropTable(
                name: "ToeicSessionAnswers");

            migrationBuilder.DropTable(
                name: "ToeicSessionTag");

            migrationBuilder.DropTable(
                name: "UserDictionaryWordScores");

            migrationBuilder.DropTable(
                name: "UserToeicPart1QuestionScores");

            migrationBuilder.DropTable(
                name: "UserToeicPart2QuestionScores");

            migrationBuilder.DropTable(
                name: "UserToeicPart3QuestionScores");

            migrationBuilder.DropTable(
                name: "UserToeicPart4QuestionScores");

            migrationBuilder.DropTable(
                name: "UserToeicPart6QuestionScores");

            migrationBuilder.DropTable(
                name: "UserToeicPart7QuestionScores");

            migrationBuilder.DropTable(
                name: "UserToeicQuestionScores");

            migrationBuilder.DropTable(
                name: "DictionaryQuizSessions");

            migrationBuilder.DropTable(
                name: "ToeicPart1Answers");

            migrationBuilder.DropTable(
                name: "ToeicPart2Answers");

            migrationBuilder.DropTable(
                name: "ToeicPart3Answers");

            migrationBuilder.DropTable(
                name: "ToeicPart4Answers");

            migrationBuilder.DropTable(
                name: "ToeicPart6Answers");

            migrationBuilder.DropTable(
                name: "ToeicPart7Answers");

            migrationBuilder.DropTable(
                name: "KnowledgeTopics");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "ToeicSessions");

            migrationBuilder.DropTable(
                name: "DictionaryWords");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart5s");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart1s");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart2s");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart3s");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart4s");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart6s");

            migrationBuilder.DropTable(
                name: "ToeicQuestionPart7s");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "ToeicConversationPart3s");

            migrationBuilder.DropTable(
                name: "ToeicTalkPart4s");

            migrationBuilder.DropTable(
                name: "ToeicPassagePart6s");

            migrationBuilder.DropTable(
                name: "ToeicPassageSetPart7s");
        }
    }
}
