using Microsoft.EntityFrameworkCore;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Services;

namespace EnglishService.UnitTests.Tags;

public class ListTagsQueryServiceTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static void SetId(object entity, object typedId)
    {
        entity.GetType().BaseType!.GetProperty("Id")!.SetValue(entity, typedId);
    }

    [Fact]
    public async Task ListAsync_Part3ConversationWithMultipleQuestions_CountsEachQuestionNotJustTheConversation()
    {
        // Arrange
        var db = CreateDbContext();
        var tag = new Tag("Business");
        SetId(tag, TagId.From(1));
        db.Tags.Add(tag);

        // One conversation, tagged once, but holding 3 questions — the count should
        // reflect the 3 questions available, not the single tagged conversation row.
        var conversation = new ToeicConversationPart3(null, "A conversation", null);
        SetId(conversation, ToeicConversationPart3Id.From(10));
        conversation.ToeicPart3Tags.Add(new ToeicPart3Tag(conversation.Id, tag.Id));
        db.ToeicConversationPart3s.Add(conversation);

        for (var i = 0; i < 3; i++)
        {
            var question = new ToeicQuestionPart3(conversation.Id, i, $"Q{i}", null);
            SetId(question, ToeicQuestionPart3Id.From(100 + i));
            db.Set<ToeicQuestionPart3>().Add(question);
        }

        await db.SaveChangesAsync();

        var service = new ListTagsQueryService(db);

        // Act
        var result = (await service.ListAsync(CancellationToken.None)).ToList();

        // Assert
        result.Count.ShouldBe(1);
        result[0].QuestionCount.ShouldBe(3);
    }

    [Fact]
    public async Task ListAsync_Part1QuestionTagged_CountsOnePerQuestion()
    {
        // Arrange
        var db = CreateDbContext();
        var tag = new Tag("Office");
        SetId(tag, TagId.From(1));
        db.Tags.Add(tag);

        var question = new ToeicQuestionPart1("img.jpg", null, null);
        SetId(question, ToeicQuestionPart1Id.From(1));
        question.ToeicQuestionPart1Tags.Add(new ToeicQuestionPart1Tag(tag.Id));
        db.ToeicQuestionPart1s.Add(question);

        await db.SaveChangesAsync();

        var service = new ListTagsQueryService(db);

        // Act
        var result = (await service.ListAsync(CancellationToken.None)).ToList();

        // Assert
        result.Count.ShouldBe(1);
        result[0].QuestionCount.ShouldBe(1);
    }

    [Fact]
    public async Task ListAsync_TagWithNoLinkedItems_ReturnsZero()
    {
        // Arrange
        var db = CreateDbContext();
        var tag = new Tag("Unused");
        SetId(tag, TagId.From(1));
        db.Tags.Add(tag);
        await db.SaveChangesAsync();

        var service = new ListTagsQueryService(db);

        // Act
        var result = (await service.ListAsync(CancellationToken.None)).ToList();

        // Assert
        result.Count.ShouldBe(1);
        result[0].QuestionCount.ShouldBe(0);
    }
}
