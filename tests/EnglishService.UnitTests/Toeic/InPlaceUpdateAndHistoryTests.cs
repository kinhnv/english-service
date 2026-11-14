using Microsoft.EntityFrameworkCore;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Infrastructure.Data;
using EnglishService.Infrastructure.Services;
using EnglishService.UseCases.Dictionary;
using EnglishService.UseCases.Toeic.Part3;

namespace EnglishService.UnitTests.Toeic;

/// <summary>Real EF (in-memory) + real repositories: updates keep child ids, history blocks deletes with 409.</summary>
public class InPlaceUpdateAndHistoryTests
{
    private readonly AppDbContext _db = new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static List<CreateToeicPart3AnswerInput> Answers(string prefix, int correct = 0) =>
        Enumerable.Range(0, 4).Select(i => new CreateToeicPart3AnswerInput($"{prefix}{i}", i == correct)).ToList();

    private async Task<ToeicConversationPart3> SeedConversation(int questions)
    {
        var c = new ToeicConversationPart3(null, "conversation", null);
        for (var i = 0; i < questions; i++)
        {
            var q = new ToeicQuestionPart3(c.Id, i, $"Q{i}", null);
            for (var a = 0; a < 4; a++) q.Answers.Add(new ToeicPart3Answer(q.Id, $"A{i}{a}", a == 0));
            c.Questions.Add(q);
        }
        _db.Add(c);
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();
        return c;
    }

    private UpdateToeicConversationPart3Handler Part3Update() =>
        new(new EfRepository<ToeicConversationPart3>(_db), new EfRepository<Tag>(_db), new EfRepository<KnowledgeTopic>(_db), new ToeicHistory(_db));

    private async Task<List<ToeicQuestionPart3>> Questions() =>
        await _db.Set<ToeicQuestionPart3>().Include(q => q.Answers).AsNoTracking().OrderBy(q => q.OrderIndex).ToListAsync();

    [Fact]
    public async Task Update_KeepsQuestionAndAnswerIds_AndChangesContent()
    {
        var c = await SeedConversation(3);
        var before = await Questions();

        var result = await Part3Update().Handle(new UpdateToeicConversationPart3Command(c.Id.Value, null, "edited", null, [], [],
            [new("Q0 edited", null, Answers("x", correct: 2)), new("Q1", null, Answers("y")), new("Q2", null, Answers("z"))]), default);

        result.IsSuccess.ShouldBeTrue();
        var after = await Questions();
        after.Select(q => q.Id).ShouldBe(before.Select(q => q.Id));
        after[0].Answers.Select(a => a.Id).OrderBy(i => i.Value).ShouldBe(before[0].Answers.Select(a => a.Id).OrderBy(i => i.Value));
        after[0].QuestionText.ShouldBe("Q0 edited");
        after[0].Answers.OrderBy(a => a.Id.Value).Select(a => (a.Text, a.IsCorrect))
            .ShouldBe([("x0", false), ("x1", false), ("x2", true), ("x3", false)]);
    }

    [Fact]
    public async Task Update_ThatDropsAnAnsweredQuestion_IsConflict_AndChangesNothing()
    {
        var c = await SeedConversation(3);
        var last = (await Questions())[2];
        _db.Add(new Part3QuizSessionAnswer(ToeicSessionId.From(1), last.Id, null, false));
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();

        var result = await Part3Update().Handle(new UpdateToeicConversationPart3Command(c.Id.Value, null, "edited", null, [], [],
            [new("Q0", null, Answers("a")), new("Q1", null, Answers("b"))]), default);

        result.Status.ShouldBe(ResultStatus.Conflict);
        (await Questions()).Count.ShouldBe(3);
    }

    [Fact]
    public async Task Update_ThatDropsAnUnansweredQuestion_Removes()
    {
        var c = await SeedConversation(3);
        var result = await Part3Update().Handle(new UpdateToeicConversationPart3Command(c.Id.Value, null, "edited", null, [], [],
            [new("Q0", null, Answers("a")), new("Q1", null, Answers("b"))]), default);

        result.IsSuccess.ShouldBeTrue();
        (await Questions()).Count.ShouldBe(2);
    }

    [Fact]
    public async Task Delete_WithHistory_IsConflict_WithoutHistory_Deletes()
    {
        var answered = await SeedConversation(1);
        var fresh = await SeedConversation(1);
        var q = await _db.Set<ToeicQuestionPart3>().AsNoTracking().FirstAsync(x => x.ToeicConversationPart3Id == answered.Id);
        _db.Add(new Part3QuizSessionAnswer(ToeicSessionId.From(1), q.Id, null, true));
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();
        var handler = new DeleteToeicConversationPart3Handler(new EfRepository<ToeicConversationPart3>(_db), new ToeicHistory(_db));

        (await handler.Handle(new DeleteToeicConversationPart3Command(answered.Id.Value), default)).Status.ShouldBe(ResultStatus.Conflict);
        (await handler.Handle(new DeleteToeicConversationPart3Command(fresh.Id.Value), default)).IsSuccess.ShouldBeTrue();
        (await _db.Set<ToeicConversationPart3>().CountAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task Part1_Update_KeepsAnswerIds()
    {
        var q = new ToeicQuestionPart1("img", null, null);
        for (var i = 0; i < 4; i++) q.Answers.Add(new ToeicPart1Answer(q.Id, $"a{i}", i == 0));
        _db.Add(q);
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();
        var before = await _db.Set<ToeicPart1Answer>().AsNoTracking().Select(a => a.Id).ToListAsync();

        var result = await new UpdateToeicQuestionPart1Handler(new EfRepository<ToeicQuestionPart1>(_db)).Handle(
            new UpdateToeicQuestionPart1Command(q.Id.Value, "img2", null, null, [], [],
                Enumerable.Range(0, 4).Select(i => new CreateToeicPart1AnswerInput($"b{i}", i == 3)).ToList()), default);

        result.IsSuccess.ShouldBeTrue();
        var after = await _db.Set<ToeicPart1Answer>().AsNoTracking().ToListAsync();
        after.Select(a => a.Id).OrderBy(i => i.Value).ShouldBe(before.OrderBy(i => i.Value));
        after.Single(a => a.IsCorrect).Text.ShouldBe("b3");
    }

    // ── root words ──

    private async Task<DictionaryWord> Word(string text, DictionaryWordId? root = null)
    {
        var w = new DictionaryWord(text, WordType.Noun, null, text);
        if (root is { } r) w.SetRootWord(r);
        _db.Add(w);
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();
        return w;
    }

    private static UpdateDictionaryWordCommand Edit(DictionaryWord w, int? root) => new(w.Id, w.Word, "Noun", null, w.VietnameseMeaning, root, []);

    [Fact]
    public async Task RootWord_MustExist_NotBeSelf_NotCycle()
    {
        var a = await Word("act");
        var b = await Word("action", a.Id);
        var c = await Word("actionable", b.Id);
        var update = new UpdateDictionaryWordHandler(new EfRepository<DictionaryWord>(_db));
        var create = new CreateDictionaryWordHandler(new EfRepository<DictionaryWord>(_db));

        (await update.Handle(Edit(a, a.Id.Value), default)).Status.ShouldBe(ResultStatus.Invalid);       // itself
        (await update.Handle(Edit(a, c.Id.Value), default)).Status.ShouldBe(ResultStatus.Invalid);       // act → actionable → action → act
        (await create.Handle(new CreateDictionaryWordCommand("x", "Noun", null, "x", 999, []), default)).Status.ShouldBe(ResultStatus.Invalid);
        (await update.Handle(Edit(c, a.Id.Value), default)).IsSuccess.ShouldBeTrue();                    // re-rooting down the chain is fine
        (await create.Handle(new CreateDictionaryWordCommand("acted", "Verb", null, "x", a.Id.Value, []), default)).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void ChildSync_UpdatesPairs_AddsMissing_ReturnsSurplus()
    {
        var children = new List<int[]> { new[] { 2, 0 }, new[] { 1, 0 }, new[] { 3, 0 } }; // [order, value]
        var removed = ChildSync.Sync(children, c => c[0], new[] { 10 }, (v, i) => new[] { i, v }, (c, v, _) => c[1] = v);
        children.Single()[1].ShouldBe(10);
        children.Single()[0].ShouldBe(1); // the lowest order was kept
        removed.Select(c => c[0]).ShouldBe([2, 3]);

        ChildSync.Sync(children, c => c[0], new[] { 10, 20 }, (v, i) => new[] { i, v }, (c, v, _) => c[1] = v);
        children.Select(c => c[1]).ShouldBe([10, 20]);
    }
}
