using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part2;

namespace EnglishService.UnitTests.Toeic;

public class ImportToeicQuestionPart2sHandlerTests
{
    private readonly IRepository<ToeicQuestionPart2> _questionRepo = Substitute.For<IRepository<ToeicQuestionPart2>>();
    private readonly IRepository<Tag> _tagRepo = Substitute.For<IRepository<Tag>>();
    private readonly ImportToeicQuestionPart2sHandler _handler;

    public ImportToeicQuestionPart2sHandlerTests()
    {
        _handler = new ImportToeicQuestionPart2sHandler(_questionRepo, _tagRepo);
        var nextQuestionId = 1;
        _questionRepo.AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var q = ci.Arg<ToeicQuestionPart2>();
                q.GetType().BaseType!.GetProperty("Id")!.SetValue(q, ToeicQuestionPart2Id.From(nextQuestionId++));
                return q;
            });
        _questionRepo.ListAsync(Arg.Any<Specification<ToeicQuestionPart2>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicQuestionPart2>());
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
    }

    private static ImportToeicPart2AnswerDto A(string text, bool correct) => new(text, correct);

    private static ImportToeicPart2QuestionDto ValidQuestion(string text, string[]? tags = null)
        => new(null, text, null, tags ?? ["Tag1"],
        [
            A("A1", true),
            A("A2", false),
            A("A3", false),
        ]);

    private static ToeicQuestionPart2 ExistingQuestion(string text, params string[] answerTexts)
    {
        var q = new ToeicQuestionPart2(null, text, null);
        q.GetType().BaseType!.GetProperty("Id")!.SetValue(q, ToeicQuestionPart2Id.From(99));
        foreach (var (t, i) in answerTexts.Select((t, i) => (t, i)))
            q.Answers.Add(new ToeicPart2Answer(q.Id, t, i == 0));
        q.RecomputeIdempotencyKey();
        return q;
    }

    [Fact]
    public async Task Handle_WithNewQuestions_ImportsAll()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });
        var command = new ImportToeicQuestionPart2sCommand(
        [
            ValidQuestion("Q1"),
            ValidQuestion("Q2"),
        ], false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(2);
        result.Value.Skipped.ShouldBe(0);
        result.Value.Errors.ShouldBeEmpty();
        await _questionRepo.Received(2).AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithinBatchDuplicate_SkipErrors_SkipsDuplicate()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
        var command = new ImportToeicQuestionPart2sCommand(
        [
            ValidQuestion("Same text"),
            ValidQuestion("Same text"),
        ], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate (QuestionText + Answers) in import batch"));
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DbDuplicate_SkipErrors_SkipsExisting()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
        _questionRepo.ListAsync(Arg.Any<Specification<ToeicQuestionPart2>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicQuestionPart2> { ExistingQuestion("Already exists", "A1", "A2", "A3") });

        var command = new ImportToeicQuestionPart2sCommand(
        [
            ValidQuestion("New question"),
            ValidQuestion("Already exists"),
        ], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InvalidAnswerCount_SkipErrors_True_SkipsAndContinues()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });
        var command = new ImportToeicQuestionPart2sCommand(
        [
            ValidQuestion("Q1"),
            // Invalid: only 2 answers
            new ImportToeicPart2QuestionDto(null, "Q2", null, ["Tag1"],
            [
                A("A1", true),
                A("A2", false),
            ]),
            ValidQuestion("Q3"),
        ], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(2);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.Count().ShouldBe(1);
        await _questionRepo.Received(2).AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InvalidAnswerCount_SkipErrors_False_StillSkipsAndImportsValid()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var command = new ImportToeicQuestionPart2sCommand(
        [
            ValidQuestion("Q1"),
            new ImportToeicPart2QuestionDto(null, "Q2", null, ["Tag1"],
            [
                A("A1", false),
                A("A2", false),
                A("A3", false),
            ]),
        ], false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MultipleCorrectAnswers_SkipErrors_True_SkipsQuestion()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
        var command = new ImportToeicQuestionPart2sCommand(
        [
            ValidQuestion("Q1"),
            new ImportToeicPart2QuestionDto(null, "Q2", null, [],
            [
                A("A1", true),
                A("A2", true),
                A("A3", false),
            ]),
        ], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("exactly 1 correct"));
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SameQuestionText_DifferentAnswers_NotDuplicate()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
        var command = new ImportToeicQuestionPart2sCommand(
        [
            ValidQuestion("Same text"), // answers A1(correct), A2, A3
            new ImportToeicPart2QuestionDto(null, "Same text", null, [],
            [
                A("B1", true),
                A("B2", false),
                A("B3", false),
            ]),
        ], false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(2);
        result.Value.Errors.ShouldBeEmpty();
    }

    [Fact]
    public async Task Handle_SameAnswersDifferentOrder_StillDuplicate()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
        var command = new ImportToeicQuestionPart2sCommand(
        [
            ValidQuestion("Same text"), // answers: A1(true), A2, A3
            new ImportToeicPart2QuestionDto(null, "Same text", null, [],
            [
                A("A3", false),
                A("A1", true),
                A("A2", false),
            ]), // same texts, different order
        ], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate (QuestionText + Answers) in import batch"));
    }

    private static Tag CreateTag(int id, string name)
    {
        var tag = new Tag(name);
        tag.GetType().BaseType!.GetProperty("Id")!.SetValue(tag, TagId.From(id));
        return tag;
    }
}
