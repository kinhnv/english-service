using Ardalis.Specification;
using Moq;
using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part1;

namespace EnglishService.UnitTests.Toeic.Part1;

public class ImportToeicQuestionPart1sHandlerTests
{
    private readonly Mock<IRepository<ToeicQuestionPart1>> _questionRepo = new();
    private readonly Mock<IRepository<Tag>> _tagRepo = new();
    private readonly ImportToeicQuestionPart1sHandler _handler;

    public ImportToeicQuestionPart1sHandlerTests()
    {
        _handler = new ImportToeicQuestionPart1sHandler(_questionRepo.Object, _tagRepo.Object);
        _tagRepo.Setup(r => r.AddAsync(It.IsAny<Tag>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tag t, CancellationToken _) => t);
        _questionRepo.Setup(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ToeicQuestionPart1 q, CancellationToken _) => q);
        _questionRepo.Setup(r => r.ListAsync(It.IsAny<ISpecification<ToeicQuestionPart1>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
    }

    private static ImportToeicQuestionPart1Input ValidQuestion(string imageUrl, string[]? tags = null)
    {
        var audioUrl = imageUrl.Replace("img", "audio").Replace(".jpg", ".mp3");
        return new ImportToeicQuestionPart1Input(
            imageUrl,
            audioUrl,
            null,
            tags ?? ["Tag1"],
            [
                new CreateToeicPart1AnswerInput("Answer A", true),
                new CreateToeicPart1AnswerInput("Answer B", false),
                new CreateToeicPart1AnswerInput("Answer C", false),
                new CreateToeicPart1AnswerInput("Answer D", false),
            ]);
    }

    private static ImportToeicQuestionPart1Input ValidQuestionNullAudio(string imageUrl, string[]? tags = null)
        => new(imageUrl, null, null, tags ?? ["Tag1"],
        [
            new CreateToeicPart1AnswerInput("Answer A", true),
            new CreateToeicPart1AnswerInput("Answer B", false),
            new CreateToeicPart1AnswerInput("Answer C", false),
            new CreateToeicPart1AnswerInput("Answer D", false),
        ]);

    [Fact]
    public async Task Handle_WithValidQuestions_ImportsAll()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestion("https://img.url/1.jpg"),
            ValidQuestion("https://img.url/2.jpg"),
            ValidQuestion("https://img.url/3.jpg"),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(3);
        result.Value.Skipped.ShouldBe(0);
        result.Value.Errors.ShouldBeEmpty();
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Exactly(3));
    }

    [Fact]
    public async Task Handle_BatchDuplicateWithSkipErrors_SkipsDuplicate()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestion("https://img.url/1.jpg"),
            ValidQuestion("https://img.url/1.jpg"),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate (ImageUrl + AudioUrl) in import batch"));
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DbDuplicateWithSkipErrors_RecordsError()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var existing = new ToeicQuestionPart1("https://img.url/existing.jpg", "https://audio.url/existing.mp3", null);
        _questionRepo.Setup(r => r.ListAsync(It.IsAny<ISpecification<ToeicQuestionPart1>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ToeicQuestionPart1> { existing });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestion("https://img.url/existing.jpg"),
            ValidQuestion("https://img.url/new.jpg"),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_SkipErrorsFalseWithDuplicate_StillSkipsAndImportsValid()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestion("https://img.url/1.jpg"),
            ValidQuestion("https://img.url/1.jpg"),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate (ImageUrl + AudioUrl) in import batch"));
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NoCorrectAnswerWithSkipErrors_RecordsError()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestion("https://img.url/1.jpg"),
            new("https://img.url/bad.jpg", "https://audio.url/bad.mp3", null, ["Tag1"],
            [
                new CreateToeicPart1AnswerInput("A", false),
                new CreateToeicPart1AnswerInput("B", false),
                new CreateToeicPart1AnswerInput("C", false),
                new CreateToeicPart1AnswerInput("D", false),
            ]),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Must have exactly 4 answers with exactly 1 correct"));
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyQuestionsList_ReturnsImportedZero()
    {
        // Arrange
        var command = new ImportToeicQuestionPart1sCommand([], true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(0);
        result.Value.Skipped.ShouldBe(0);
        result.Value.Errors.ShouldBeEmpty();
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_QuestionWithNullAudioUrl_ImportsSuccessfully()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestionNullAudio("https://img.url/1.jpg"),
            ValidQuestionNullAudio("https://img.url/2.jpg"),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(2);
        result.Value.Skipped.ShouldBe(0);
        result.Value.Errors.ShouldBeEmpty();
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Handle_BatchDuplicateWithBothNullAudio_DetectsDuplicate()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestionNullAudio("https://img.url/dup.jpg"),
            ValidQuestionNullAudio("https://img.url/dup.jpg"),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate (ImageUrl + AudioUrl) in import batch"));
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DbDuplicateWithNullAudio_ReportsExists()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var existing = new ToeicQuestionPart1("https://img.url/existing.jpg", null, null);
        _questionRepo.Setup(r => r.ListAsync(It.IsAny<ISpecification<ToeicQuestionPart1>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ToeicQuestionPart1> { existing });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestionNullAudio("https://img.url/existing.jpg"),
            ValidQuestionNullAudio("https://img.url/new.jpg"),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(1);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("already exists in database"));
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_MixNullAndNonNullAudioInBatch_SkipsOnlyDuplicate()
    {
        // Arrange
        _tagRepo.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tag> { new("Tag1") });

        var questions = new List<ImportToeicQuestionPart1Input>
        {
            ValidQuestionNullAudio("https://img.url/a.jpg"),
            ValidQuestion("https://img.url/b.jpg"),
            ValidQuestionNullAudio("https://img.url/a.jpg"),   // duplicate of #0 (same ImageUrl + null AudioUrl)
            ValidQuestion("https://img.url/c.jpg"),
        };
        var command = new ImportToeicQuestionPart1sCommand(questions, true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Imported.ShouldBe(3);
        result.Value.Skipped.ShouldBe(1);
        result.Value.Errors.ShouldContain(e => e.Reason.Contains("Duplicate (ImageUrl + AudioUrl) in import batch"));
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Exactly(3));
    }
}
