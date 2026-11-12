using Moq;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part3;

namespace EnglishService.UnitTests.Toeic.Part3;

public class CreateToeicConversationPart3HandlerTests
{
    private readonly Mock<IRepository<ToeicConversationPart3>> _repo = new();
    private readonly Mock<IReadRepository<Tag>> _tagRepo = new();
    private readonly Mock<IReadRepository<KnowledgeTopic>> _knowledgeTopicRepo = new();
    private readonly CreateToeicConversationPart3Handler _handler;

    public CreateToeicConversationPart3HandlerTests()
    {
        _handler = new CreateToeicConversationPart3Handler(_repo.Object, _tagRepo.Object, _knowledgeTopicRepo.Object);
        _repo.Setup(r => r.AddAsync(It.IsAny<ToeicConversationPart3>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ToeicConversationPart3 e, CancellationToken _) => e);
    }

    private static CreateToeicConversationPart3Command ValidCommand(int[]? knowledgeTopicIds = null)
    {
        return new CreateToeicConversationPart3Command(
            null,
            "Conversation text",
            null,
            [1],
            knowledgeTopicIds ?? [],
            [
                new CreateToeicPart3QuestionInput("Q1", null,
                [
                    new CreateToeicPart3AnswerInput("A", true),
                    new CreateToeicPart3AnswerInput("B", false),
                    new CreateToeicPart3AnswerInput("C", false),
                    new CreateToeicPart3AnswerInput("D", false),
                ]),
            ]);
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

        var command = ValidCommand([1, 2]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _repo.Verify(r => r.AddAsync(
            It.Is<ToeicConversationPart3>(e => e.KnowledgeLinks.Count == 2),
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

        var command = ValidCommand([99]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsInvalid().ShouldBeTrue();
        _repo.Verify(r => r.AddAsync(It.IsAny<ToeicConversationPart3>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_NoQuestions_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicConversationPart3Command(
            null, "Conversation text", null, [], [], []);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsInvalid().ShouldBeTrue();
        _repo.Verify(r => r.AddAsync(It.IsAny<ToeicConversationPart3>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
