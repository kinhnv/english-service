using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.UnitTests.Toeic;

public class ImportToeicQuestionPart5sHandlerTests
{
    private readonly IRepository<ToeicQuestionPart5> _questionRepo = Substitute.For<IRepository<ToeicQuestionPart5>>();
    private readonly IRepository<ToeicQuestionPart5Tag> _tagAssocRepo = Substitute.For<IRepository<ToeicQuestionPart5Tag>>();
    private readonly IRepository<Tag> _tagRepo = Substitute.For<IRepository<Tag>>();
    private readonly ImportToeicQuestionPart5sHandler _handler;

    public ImportToeicQuestionPart5sHandlerTests()
    {
        _handler = new ImportToeicQuestionPart5sHandler(_questionRepo, _tagAssocRepo, _tagRepo);
        _tagRepo.AddAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>()).Returns(ci => ci.Arg<Tag>());
        var nextQuestionId = 1;
        _questionRepo.AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var q = ci.Arg<ToeicQuestionPart5>();
                q.GetType().BaseType!.GetProperty("Id")!.SetValue(q, ToeicQuestionPart5Id.From(nextQuestionId++));
                return q;
            });
        _questionRepo.ListAsync(Arg.Any<Specification<ToeicQuestionPart5>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicQuestionPart5>());
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
    }

    private static Tag CreateTag(int id, string name)
    {
        var tag = new Tag(name);
        tag.GetType().BaseType!.GetProperty("Id")!.SetValue(tag, TagId.From(id));
        return tag;
    }

    private static ImportQuestionItem ValidQuestion(string text, string[]? tags = null)
    {
        return new ImportQuestionItem(text, null, tags ?? ["Tag1"],
        [
            new AnswerInput("A1", true),
            new AnswerInput("A2", false),
            new AnswerInput("A3", false),
            new AnswerInput("A4", false),
        ]);
    }

    private static ToeicQuestionPart5 ToeicQuestionPart5WithAnswers(string text, params string[] answerTexts)
    {
        var q = new ToeicQuestionPart5(text, null);
        foreach (var (t, i) in answerTexts.Select((t, i) => (t, i)))
            q.Answers.Add(new ToeicAnswer(q.Id, t, i == 0));
        q.RecomputeIdempotencyKey(answerTexts);
        return q;
    }

    [Fact]
    public async Task Handle_WithValidQuestions_ImportsAll()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Q1"),
            ValidQuestion("Q2"),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(2);
        result.Value.Skipped.ShouldBe(0);
        result.Value.Errors.ShouldBeEmpty();
        await _questionRepo.Received(2).AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SkipErrors_True_SkipsInvalidAndImportsRest()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag> { CreateTag(1, "Tag1") });

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Q1"),
            // Invalid: only 3 answers
            new ImportQuestionItem("Q2", null, ["Tag1"],
            [
                new AnswerInput("A1", true),
                new AnswerInput("A2", false),
                new AnswerInput("A3", false),
            ]),
            ValidQuestion("Q3"),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(2);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.Count().ShouldBe(1);
        await _questionRepo.Received(2).AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SkipErrors_False_WithInvalid_StillSkipsAndImportsValid()
    {
        // Arrange
        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Q1"),
            // Invalid: 4 answers but none correct
            new ImportQuestionItem("Q2", null, ["Tag1"],
            [
                new AnswerInput("A1", false),
                new AnswerInput("A2", false),
                new AnswerInput("A3", false),
                new AnswerInput("A4", false),
            ]),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithinBatchDuplicate_SkipErrors_SkipsDuplicate()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());
        _questionRepo.ListAsync(Arg.Any<Specification<ToeicQuestionPart5>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicQuestionPart5>());

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Same text"),
            ValidQuestion("Same text"), // duplicate
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate question (text + answers) in import batch"));
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SameTextDifferentAnswers_NotConsideredDuplicate()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Same text"), // answers: A1(correct), A2, A3, A4
            new ImportQuestionItem("Same text", null, ["Tag1"],
            [
                new AnswerInput("B1", true),
                new AnswerInput("B2", false),
                new AnswerInput("B3", false),
                new AnswerInput("B4", false),
            ]),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(2);
        result.Value.Errors.ShouldBeEmpty();
    }

    [Fact]
    public async Task Handle_WithinBatchDuplicate_SkipErrors_False_StillSkipsAndImportsValid()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Same text"),
            ValidQuestion("Same text"),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DbDuplicate_SkipErrors_SkipsExisting()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());

        var existingQuestion = ToeicQuestionPart5WithAnswers("Already exists", "A1", "A2", "A3", "A4");
        _questionRepo.ListAsync(Arg.Any<Specification<ToeicQuestionPart5>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicQuestionPart5> { existingQuestion });

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("New question"),
            ValidQuestion("Already exists"),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DbDuplicate_SkipErrors_False_StillSkipsAndReportsError()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());

        var existingQuestion = ToeicQuestionPart5WithAnswers("Already exists", "A1", "A2", "A3", "A4");
        _questionRepo.ListAsync(Arg.Any<Specification<ToeicQuestionPart5>>(), Arg.Any<CancellationToken>())
            .Returns(new List<ToeicQuestionPart5> { existingQuestion });

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Already exists"),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateTagNamesInQuestion_SkipErrors_SkipsQuestion()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Q1"),
            new ImportQuestionItem("Q2", null, ["Math", "Math"],
            [
                new AnswerInput("A1", true),
                new AnswerInput("A2", false),
                new AnswerInput("A3", false),
                new AnswerInput("A4", false),
            ]),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate tag names"));
        await _questionRepo.Received(1).AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateTagNamesInQuestion_SkipErrors_False_StillSkipsQuestion()
    {
        // Arrange
        var questions = new List<ImportQuestionItem>
        {
            new ImportQuestionItem("Q1", null, ["Science", "science"],
            [
                new AnswerInput("A1", true),
                new AnswerInput("A2", false),
                new AnswerInput("A3", false),
                new AnswerInput("A4", false),
            ]),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate tag names"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AutoCreatesNewTags()
    {
        // Arrange
        _tagRepo.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Tag>());

        var questions = new List<ImportQuestionItem>
        {
            ValidQuestion("Q1", ["NewTag1", "NewTag2"]),
        };
        var command = new ImportToeicQuestionPart5sCommand(questions, false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        await _tagRepo.Received(2).AddAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
        await _tagRepo.Received(1).AddAsync(Arg.Is<Tag>(t => t.Name == "NewTag1"), Arg.Any<CancellationToken>());
        await _tagRepo.Received(1).AddAsync(Arg.Is<Tag>(t => t.Name == "NewTag2"), Arg.Any<CancellationToken>());
    }
}
