using Moq;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part1;

namespace EnglishService.UnitTests.Toeic.Part1;

public class UpdateToeicQuestionPart1HandlerTests
{
    private readonly Mock<IRepository<ToeicQuestionPart1>> _repository = new();
    private readonly UpdateToeicQuestionPart1Handler _handler;

    public UpdateToeicQuestionPart1HandlerTests()
    {
        _handler = new UpdateToeicQuestionPart1Handler(_repository.Object);
    }

    private static ToeicQuestionPart1 CreateEntity()
    {
        var entity = new ToeicQuestionPart1(
            "https://img.url/old.jpg",
            "https://audio.url/old.mp3",
            null);
        entity.Answers.Add(new ToeicPart1Answer(entity.Id, "Old A", true));
        entity.Answers.Add(new ToeicPart1Answer(entity.Id, "Old B", false));
        entity.Answers.Add(new ToeicPart1Answer(entity.Id, "Old C", false));
        entity.Answers.Add(new ToeicPart1Answer(entity.Id, "Old D", false));
        return entity;
    }

    private static UpdateToeicQuestionPart1Command ValidCommand(int id = 1, string? audioUrl = "https://audio.url/test.mp3", int[]? KnowledgeTopicIds = null)
    {
        return new UpdateToeicQuestionPart1Command(
            id,
            "https://img.url/test.jpg",
            audioUrl,
            null,
            [1],
            KnowledgeTopicIds ?? [],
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
        var entity = CreateEntity();
        _repository.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicQuestionPart1ByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var command = ValidCommand(audioUrl: null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _repository.Verify(r => r.UpdateAsync(
            It.Is<ToeicQuestionPart1>(q => q.AudioUrl == null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithAudioUrl_ReturnsSuccess()
    {
        // Arrange
        var entity = CreateEntity();
        _repository.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicQuestionPart1ByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var command = ValidCommand(audioUrl: "https://audio.url/test.mp3");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _repository.Verify(r => r.UpdateAsync(
            It.Is<ToeicQuestionPart1>(q => q.AudioUrl == "https://audio.url/test.mp3"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EntityNotFound_ReturnsFailure()
    {
        // Arrange
        _repository.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicQuestionPart1ByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ToeicQuestionPart1?)null);

        var command = ValidCommand();

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsNotFound().ShouldBeTrue();
        _repository.Verify(r => r.UpdateAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_InvalidAnswers_ReturnsInvalid()
    {
        // Arrange
        var command = new UpdateToeicQuestionPart1Command(
            1,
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
        _repository.Verify(r => r.UpdateAsync(It.IsAny<ToeicQuestionPart1>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithNewKnowledgeTopicIds_ClearsOldAndAddsNew()
    {
        // Arrange
        var entity = CreateEntity();
        entity.KnowledgeLinks.Add(new ToeicPart1Knowledge(KnowledgeTopicId.From(99)));
        entity.KnowledgeLinks.Add(new ToeicPart1Knowledge(KnowledgeTopicId.From(88)));
        _repository.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicQuestionPart1ByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var command = ValidCommand(KnowledgeTopicIds: [1, 2]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _repository.Verify(r => r.UpdateAsync(
            It.Is<ToeicQuestionPart1>(q =>
                q.KnowledgeLinks.Count == 2 &&
                q.KnowledgeLinks.Any(k => k.KnowledgeTopicId == KnowledgeTopicId.From(1)) &&
                q.KnowledgeLinks.Any(k => k.KnowledgeTopicId == KnowledgeTopicId.From(2))),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_ClearsAllKnowledgeLinks()
    {
        // Arrange
        var entity = CreateEntity();
        entity.KnowledgeLinks.Add(new ToeicPart1Knowledge(KnowledgeTopicId.From(99)));
        entity.KnowledgeLinks.Add(new ToeicPart1Knowledge(KnowledgeTopicId.From(88)));
        _repository.Setup(r => r.FirstOrDefaultAsync(
            It.IsAny<GetToeicQuestionPart1ByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var command = ValidCommand(id: 1, KnowledgeTopicIds: []);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _repository.Verify(r => r.UpdateAsync(
            It.Is<ToeicQuestionPart1>(q => q.KnowledgeLinks.Count == 0),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
