using EnglishService.UseCases.Toeic.Part6;

namespace EnglishService.UnitTests.Toeic;

public class ImportToeicPassagePart6sHandlerTests
{
    private readonly IRepository<ToeicPassagePart6> _passageRepo = Substitute.For<IRepository<ToeicPassagePart6>>();
    private readonly IRepository<Tag> _tagRepo = Substitute.For<IRepository<Tag>>();
    private readonly ImportToeicPassagePart6sHandler _handler;

    public ImportToeicPassagePart6sHandlerTests()
    {
        _handler = new ImportToeicPassagePart6sHandler(_passageRepo, _tagRepo);
        _tagRepo.AddAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>()).Returns(ci => ci.Arg<Tag>());
        var nextId = 1;
        _passageRepo.AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var p = ci.Arg<ToeicPassagePart6>();
                p.GetType().BaseType!.GetProperty("Id")!.SetValue(p, ToeicPassagePart6Id.From(nextId++));
                return p;
            });
        _passageRepo.ListAsync(Arg.Any<Specification<ToeicPassagePart6>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicPassagePart6>());
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
    }

    private static PassagePart6ImportInput ValidPassage(string text, string[]? tags = null)
    {
        return new PassagePart6ImportInput(
            "Title", text, "Explanation", tags ?? ["Tag1"],
            Enumerable.Range(0, 4).Select(i => new QuestionPart6Input(
                i, $"Q {i} explanation",
                [
                    new AnswerPart6Input($"A{i}1", true),
                    new AnswerPart6Input($"A{i}2", false),
                    new AnswerPart6Input($"A{i}3", false),
                    new AnswerPart6Input($"A{i}4", false),
                ])));
    }

    private static ToeicPassagePart6 PassageWithText(string text, int id)
    {
        var p = new ToeicPassagePart6("Title", text, null);
        p.GetType().BaseType!.GetProperty("Id")!.SetValue(p, ToeicPassagePart6Id.From(id));
        return p;
    }

    [Fact]
    public async Task Handle_WithValidBatch_ImportsAll()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var command = new ImportToeicPassagePart6sCommand(
            [ValidPassage("_____ _____ _____ _____. A"), ValidPassage("_____ _____ _____ _____. B")], false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(2);
        result.Value.Skipped.ShouldBe(0);
        result.Value.Errors.ShouldBeEmpty();
        await _passageRepo.Received(2).AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithinBatchDuplicate_SkipErrorsFalse_StillSkipsAndImportsValid()
    {
        // Arrange
        var command = new ImportToeicPassagePart6sCommand(
            [ValidPassage("same text _____ _____ _____ _____."), ValidPassage("same text _____ _____ _____ _____.")], false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate passage text in import batch"));
        await _passageRepo.Received(1).AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithinBatchDuplicate_SkipErrorsTrue_SkipsDuplicate()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var command = new ImportToeicPassagePart6sCommand(
            [ValidPassage("dup _____ _____ _____ _____."), ValidPassage("dup _____ _____ _____ _____.")], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate passage text in import batch"));
        await _passageRepo.Received(1).AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DbDuplicate_SkipErrorsFalse_StillSkipsAndReportsError()
    {
        // Arrange
        _passageRepo.ListAsync(Arg.Any<Specification<ToeicPassagePart6>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicPassagePart6> { PassageWithText("already in db _____ _____ _____ _____.", 99) });

        var command = new ImportToeicPassagePart6sCommand(
            [ValidPassage("already in db _____ _____ _____ _____.")], false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        await _passageRepo.DidNotReceive().AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DbDuplicate_SkipErrorsTrue_SkipsExisting()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
        _passageRepo.ListAsync(Arg.Any<Specification<ToeicPassagePart6>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicPassagePart6> { PassageWithText("exists db _____ _____ _____ _____.", 99) });

        var command = new ImportToeicPassagePart6sCommand(
            [
                ValidPassage("new one _____ _____ _____ _____."),
                ValidPassage("exists db _____ _____ _____ _____."),
            ], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        await _passageRepo.Received(1).AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TooFewBlanks_SkipErrorsFalse_StillSkipsInvalid()
    {
        // Arrange
        var invalidAnswers = Enumerable.Range(0, 4).Select(i => new AnswerPart6Input($"A{i}", i == 0)).ToArray();
        var invalid = new PassagePart6ImportInput(
            "Title", "only _____ two blanks.", null, ["Tag1"],
            Enumerable.Range(0, 4).Select(i => new QuestionPart6Input(i, null, invalidAnswers)));
        var command = new ImportToeicPassagePart6sCommand([invalid], false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("exactly 4"));
        await _passageRepo.DidNotReceive().AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TooFewBlanks_SkipErrorsTrue_SkipsInvalid()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var invalidAnswers = Enumerable.Range(0, 4).Select(i => new AnswerPart6Input($"A{i}", i == 0)).ToArray();
        var invalid = new PassagePart6ImportInput(
            "Title", "only _____ two blanks.", null, ["Tag1"],
            Enumerable.Range(0, 4).Select(i => new QuestionPart6Input(i, null, invalidAnswers)));
        var command = new ImportToeicPassagePart6sCommand(
            [ValidPassage("good _____ _____ _____ _____."), invalid], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("exactly 4"));
        await _passageRepo.Received(1).AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AutoCreatesNewTags()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());

        var command = new ImportToeicPassagePart6sCommand(
            [ValidPassage("_____ _____ _____ _____. tag", ["NewTag1", "NewTag2"])], false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        await _tagRepo.Received(2).AddAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
        await _tagRepo.Received(1).AddAsync(Arg.Is<Tag>(t => t.Name == "NewTag1"), Arg.Any<CancellationToken>());
        await _tagRepo.Received(1).AddAsync(Arg.Is<Tag>(t => t.Name == "NewTag2"), Arg.Any<CancellationToken>());
    }

    private static Tag CreateTag(int id, string name)
    {
        var tag = new Tag(name);
        tag.GetType().BaseType!.GetProperty("Id")!.SetValue(tag, TagId.From(id));
        return tag;
    }
}
