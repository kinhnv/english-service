using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic.Part7;

namespace EnglishService.UnitTests.Toeic;

public class ImportToeicPassageSetPart7HandlerTests
{
    private readonly IRepository<ToeicPassageSetPart7> _setRepo = Substitute.For<IRepository<ToeicPassageSetPart7>>();
    private readonly IRepository<Tag> _tagRepo = Substitute.For<IRepository<Tag>>();
    private readonly ImportToeicPassageSetPart7sHandler _handler;

    public ImportToeicPassageSetPart7HandlerTests()
    {
        _handler = new ImportToeicPassageSetPart7sHandler(_setRepo, _tagRepo);
        _tagRepo.AddAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>()).Returns(ci => ci.Arg<Tag>());
        var nextId = 1;
        _setRepo.AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var s = ci.Arg<ToeicPassageSetPart7>();
                s.GetType().BaseType!.GetProperty("Id")!.SetValue(s, ToeicPassageSetPart7Id.From(nextId++));
                return s;
            });
        _setRepo.ListAsync(Arg.Any<Specification<ToeicPassageSetPart7>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicPassageSetPart7>());
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
    }

    private static PassageSetPart7ImportInput ValidSet(string text, string[]? tags = null)
        => new(
            [new PassagePart7Input(0, "Email", "Title", text)],
            "Explanation",
            tags ?? ["Tag1"],
            Enumerable.Range(0, 2).Select(i => new QuestionPart7Input(
                i, $"Q {i}", null,
                [
                    new AnswerPart7Input($"A{i}1", true),
                    new AnswerPart7Input($"A{i}2", false),
                    new AnswerPart7Input($"A{i}3", false),
                    new AnswerPart7Input($"A{i}4", false),
                ])));

    private static ToeicPassageSetPart7 SetWithText(string text, int id)
    {
        var set = new ToeicPassageSetPart7(1, "Explanation");
        set.Passages.Add(new ToeicPassagePart7(set.Id, 0, PassagePart7Type.Email, null, text));
        set.RecomputeIdempotencyKey();
        set.GetType().BaseType!.GetProperty("Id")!.SetValue(set, ToeicPassageSetPart7Id.From(id));
        return set;
    }

    private static Tag CreateTag(int id, string name)
    {
        var tag = new Tag(name);
        tag.GetType().BaseType!.GetProperty("Id")!.SetValue(tag, TagId.From(id));
        return tag;
    }

    [Fact]
    public async Task Handle_ValidSingleSet_ImportsOne()
    {
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var command = new ImportToeicPassageSetPart7sCommand([ValidSet("Unique text one.")], false);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(0);
        result.Value.Errors.ShouldBeEmpty();
        await _setRepo.Received(1).AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithinBatchDuplicate_SkipErrorsFalse_StillSkipsAndImportsValid()
    {
        var command = new ImportToeicPassageSetPart7sCommand(
            [ValidSet("dup text."), ValidSet("dup text.")], false);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate passage set in import batch"));
        await _setRepo.Received(1).AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithinBatchDuplicate_SkipErrorsTrue_SkipsDuplicate()
    {
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var command = new ImportToeicPassageSetPart7sCommand(
            [ValidSet("dup text."), ValidSet("dup text.")], true);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate passage set in import batch"));
        await _setRepo.Received(1).AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DbDuplicate_SkipErrorsFalse_StillSkipsAndReportsError()
    {
        _setRepo.ListAsync(Arg.Any<Specification<ToeicPassageSetPart7>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicPassageSetPart7> { SetWithText("already in db.", 99) });

        var command = new ImportToeicPassageSetPart7sCommand([ValidSet("already in db.")], false);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        await _setRepo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DbDuplicate_SkipErrorsTrue_SkipsExisting()
    {
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
        _setRepo.ListAsync(Arg.Any<Specification<ToeicPassageSetPart7>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicPassageSetPart7> { SetWithText("exists db.", 99) });

        var command = new ImportToeicPassageSetPart7sCommand(
            [ValidSet("new one."), ValidSet("exists db.")], true);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        await _setRepo.Received(1).AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SinglePassageWrongQuestionCount_SkipErrorsTrue_ReportsError()
    {
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var invalid = new PassageSetPart7ImportInput(
            [new PassagePart7Input(0, "Email", "Title", "one passage.")],
            "Explanation", ["Tag1"],
            [ValidSet("x.").Questions.First()]);
        var command = new ImportToeicPassageSetPart7sCommand([invalid], true);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("PassageCount=1 requires 2, 3, or 4 questions"));
        await _setRepo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WrongAnswerCount_SkipErrorsTrue_ReportsError()
    {
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var badAnswers = new AnswerPart7Input[]
        {
            new("A1", true), new("A2", false), new("A3", false),
        };
        var invalid = new PassageSetPart7ImportInput(
            [new PassagePart7Input(0, "Email", "Title", "wrong answers.")],
            "Explanation", ["Tag1"],
            [new QuestionPart7Input(0, "Q", null, badAnswers), new QuestionPart7Input(1, "Q", null, badAnswers)]);
        var command = new ImportToeicPassageSetPart7sCommand([invalid], true);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(2);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("must have exactly 4 answers"));
        await _setRepo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NotExactlyOneCorrect_SkipErrorsTrue_ReportsError()
    {
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var twoCorrect = new AnswerPart7Input[]
        {
            new("A1", true), new("A2", true), new("A3", false), new("A4", false),
        };
        var invalid = new PassageSetPart7ImportInput(
            [new PassagePart7Input(0, "Email", "Title", "two correct.")],
            "Explanation", ["Tag1"],
            [new QuestionPart7Input(0, "Q", null, twoCorrect), new QuestionPart7Input(1, "Q", null, twoCorrect)]);
        var command = new ImportToeicPassageSetPart7sCommand([invalid], true);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(2);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("must have exactly 1 correct answer"));
        await _setRepo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MixedValidAndInvalid_SkipErrorsTrue_ImportsOnlyValid()
    {
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var badAnswers = new AnswerPart7Input[]
        {
            new("A1", true), new("A2", false), new("A3", false),
        };
        var invalid = new PassageSetPart7ImportInput(
            [new PassagePart7Input(0, "Email", "Title", "bad.")],
            "Explanation", ["Tag1"],
            [new QuestionPart7Input(0, "Q", null, badAnswers), new QuestionPart7Input(1, "Q", null, badAnswers)]);
        var command = new ImportToeicPassageSetPart7sCommand(
            [ValidSet("good set."), invalid], true);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(2);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("must have exactly 4 answers"));
        await _setRepo.Received(1).AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ReusesExistingTagsAndCreatesNew()
    {
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Existing") });

        var command = new ImportToeicPassageSetPart7sCommand(
            [ValidSet("tag set.", ["Existing", "NewTag"])], false);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        await _tagRepo.Received(1).AddAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
        await _tagRepo.Received(1).AddAsync(Arg.Is<Tag>(t => t.Name == "NewTag"), Arg.Any<CancellationToken>());
        await _tagRepo.DidNotReceive().AddAsync(Arg.Is<Tag>(t => t.Name == "Existing"), Arg.Any<CancellationToken>());
    }
}
