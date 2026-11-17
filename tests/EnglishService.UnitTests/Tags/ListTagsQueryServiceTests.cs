using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Services;

namespace EnglishService.UnitTests.Tags;

public class ListTagsQueryServiceTests
{
    private static ToeicAnswerContent[] Answers(int n) => Enumerable.Range(0, n).Select(i => new ToeicAnswerContent($"a{i}", i == 0)).ToArray();

    [Fact]
    public async Task CountsQuestionsOfTaggedItems_SeveralPerMultiQuestionItem()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var office = new Tag("Office");
        var unused = new Tag("Unused");
        db.Tags.AddRange(office, unused);
        await db.SaveChangesAsync();

        var conversation = ToeicItem.Create(ToeicPart.Part3, new ToeicContent(null, "M: hi", null, null, null, [],
            Enumerable.Range(0, 3).Select(i => new ToeicQuestionContent($"q{i}", null, Answers(4))).ToList())).Value;
        conversation.SetTags([office.Id]);
        var photo = ToeicItem.Create(ToeicPart.Part1, new ToeicContent(null, null, new ToeicFile("image/png", [1]), null, null, [],
            [new ToeicQuestionContent(null, null, Answers(4))])).Value;
        photo.SetTags([office.Id]);
        db.ToeicItems.AddRange(conversation, photo);
        await db.SaveChangesAsync();

        var result = (await new ListTagsQueryService(db).ListAsync(default)).ToDictionary(t => t.Name, t => t.QuestionCount);

        result["Office"].ShouldBe(4); // 3 conversation questions + 1 photo question
        result["Unused"].ShouldBe(0);
    }

    [Fact]
    public async Task CountsWordsCarryingTheTag()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var office = new Tag("Office");
        var unused = new Tag("Unused");
        db.Tags.AddRange(office, unused);
        await db.SaveChangesAsync();
        var desk = new DictionaryWord("desk", WordType.Noun, null, "bàn");
        var chair = new DictionaryWord("chair", WordType.Noun, null, "ghế");
        db.DictionaryWords.AddRange(desk, chair, new DictionaryWord("apple", WordType.Noun, null, "táo"));
        await db.SaveChangesAsync();
        desk.AddTag(new DictionaryWordTag(desk.Id, office.Id));
        chair.AddTag(new DictionaryWordTag(chair.Id, office.Id));
        await db.SaveChangesAsync();

        var result = (await new ListTagsQueryService(db).ListAsync(default)).ToDictionary(t => t.Name, t => t.WordCount);

        result["Office"].ShouldBe(2);
        result["Unused"].ShouldBe(0);
    }
}
