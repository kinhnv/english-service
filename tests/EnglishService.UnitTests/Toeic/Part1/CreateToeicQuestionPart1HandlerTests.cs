using Moq;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part1;

namespace EnglishService.UnitTests.Toeic.Part1;

public class CreateToeicQuestionPart1HandlerTests
{
    private readonly Mock<IRepository<ToeicQuestionPart1>> _questionRepo = new();
    private readonly Mock<IReadRepository<Tag>> _tagRepo = new();
    private readonly Mock<IReadRepository<KnowledgeTopic>> _knowledgeTopicRepo = new();
    private readonly CreateToeicQuestionPart1Handler _handler;

    public CreateToeicQuestionPart1HandlerTests()
    {
        _handler = new CreateToeicQuestionPart1Handler(_questionRepo.Object, _tagRepo.Object, _knowledgeTopicRepo.Object);
        _questionRepo.Setup(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ToeicQuestionPart1 q, CancellationToken _) => q);
    }

    private static CreateToeicQuestionPart1Command ValidCommand(string? audioUrl = "https://audio.url/test.mp3")
    {
        return new CreateToeicQuestionPart1Command(
            "https://img.url/test.jpg",
            audioUrl,
            null,
            [1],
            [],
            [
                new CreateToeicPart1AnswerInput("Answer A", true),
                new CreateToeicPart1AnswerInput("Answer B", false),
                new CreateToeicPart1AnswerInput("Answer C", false),
                new CreateToeicPart1AnswerInput("Answer D", false),
            ]);
    }

    [Fact]
    public async Task Handle_NullAudioUrl_ReturnsSuccess()
    {
        // Arrange
        _tagRepo.Setup(r => r.GetByIdAsync(TagId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tag("Tag1"));

        var command = ValidCommand(null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _questionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicQuestionPart1>(q => q.AudioUrl == null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithAudioUrl_ReturnsSuccess()
    {
        // Arrange
        _tagRepo.Setup(r => r.GetByIdAsync(TagId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tag("Tag1"));

        var command = ValidCommand("https://audio.url/test.mp3");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _questionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicQuestionPart1>(q => q.AudioUrl == "https://audio.url/test.mp3"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidAnswers_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicQuestionPart1Command(
            "https://img.url/test.jpg",
            null,
            null,
            [1],
            [],
            [
                new CreateToeicPart1AnswerInput("Answer A", true),
                new CreateToeicPart1AnswerInput("Answer B", true),
            ]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsInvalid().ShouldBeTrue();
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TagNotFound_ReturnsInvalid()
    {
        // Arrange
        _tagRepo.Setup(r => r.GetByIdAsync(TagId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tag?)null);

        var command = ValidCommand(null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsInvalid().ShouldBeTrue();
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_NoKnowledgeLinks()
    {
        // Arrange
        _tagRepo.Setup(r => r.GetByIdAsync(TagId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tag("Tag1"));

        var command = ValidCommand(null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _questionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicQuestionPart1>(q => q.KnowledgeLinks.Count == 0),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithKnowledgeTopicIds_AddsKnowledgeLinks()
    {
        // Arrange
        _tagRepo.Setup(r => r.GetByIdAsync(TagId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tag("Tag1"));
        _knowledgeTopicRepo.Setup(r => r.GetByIdAsync(KnowledgeTopicId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic1"));
        _knowledgeTopicRepo.Setup(r => r.GetByIdAsync(KnowledgeTopicId.From(2), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic2"));

        var command = new CreateToeicQuestionPart1Command(
            "https://img.url/test.jpg",
            null,
            null,
            [1],
            [1, 2],
            [
                new CreateToeicPart1AnswerInput("Answer A", true),
                new CreateToeicPart1AnswerInput("Answer B", false),
                new CreateToeicPart1AnswerInput("Answer C", false),
                new CreateToeicPart1AnswerInput("Answer D", false),
            ]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _questionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicQuestionPart1>(q => q.KnowledgeLinks.Count == 2),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_KnowledgeTopicNotFound_ReturnsInvalid()
    {
        // Arrange
        _tagRepo.Setup(r => r.GetByIdAsync(TagId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tag("Tag1"));
        _knowledgeTopicRepo.Setup(r => r.GetByIdAsync(KnowledgeTopicId.From(99), It.IsAny<CancellationToken>()))
            .ReturnsAsync((KnowledgeTopic?)null);

        var command = new CreateToeicQuestionPart1Command(
            "https://img.url/test.jpg",
            null,
            null,
            [1],
            [99],
            [
                new CreateToeicPart1AnswerInput("Answer A", true),
                new CreateToeicPart1AnswerInput("Answer B", false),
                new CreateToeicPart1AnswerInput("Answer C", false),
                new CreateToeicPart1AnswerInput("Answer D", false),
            ]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsInvalid().ShouldBeTrue();
        _questionRepo.Verify(r => r.AddAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithDuplicateKnowledgeTopicIds_AddsDistinct()
    {
        // Arrange
        _tagRepo.Setup(r => r.GetByIdAsync(TagId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tag("Tag1"));
        _knowledgeTopicRepo.Setup(r => r.GetByIdAsync(KnowledgeTopicId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic1"));

        var command = new CreateToeicQuestionPart1Command(
            "https://img.url/test.jpg",
            null,
            null,
            [1],
            [1, 1],
            [
                new CreateToeicPart1AnswerInput("Answer A", true),
                new CreateToeicPart1AnswerInput("Answer B", false),
                new CreateToeicPart1AnswerInput("Answer C", false),
                new CreateToeicPart1AnswerInput("Answer D", false),
            ]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _questionRepo.Verify(r => r.AddAsync(
            It.Is<ToeicQuestionPart1>(q => q.KnowledgeLinks.Count == 1),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
