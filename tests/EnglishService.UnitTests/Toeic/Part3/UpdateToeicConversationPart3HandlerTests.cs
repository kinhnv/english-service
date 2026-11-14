using Moq;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part3;

namespace EnglishService.UnitTests.Toeic.Part3;

public class UpdateToeicConversationPart3HandlerTests
{
    private readonly Mock<IRepository<ToeicConversationPart3>> _repo = new();
    private readonly Mock<IReadRepository<Tag>> _tagRepo = new();
    private readonly Mock<IReadRepository<KnowledgeTopic>> _knowledgeTopicRepo = new();
    private readonly UpdateToeicConversationPart3Handler _handler;

    public UpdateToeicConversationPart3HandlerTests()
    {
        _handler = new UpdateToeicConversationPart3Handler(_repo.Object, _tagRepo.Object, _knowledgeTopicRepo.Object, new Mock<EnglishService.UseCases.Common.IToeicHistory>().Object);
    }

    private static ToeicConversationPart3 CreateEntityWithId(int id)
    {
        var entity = new ToeicConversationPart3("old.mp3", "Old conversation", "Old explanation");
        typeof(EntityBase<ToeicConversationPart3, ToeicConversationPart3Id>)
            .GetProperty("Id")!
            .SetValue(entity, ToeicConversationPart3Id.From(id));
        return entity;
    }

    private static UpdateToeicConversationPart3Command ValidCommand(int id = 1, int[]? knowledgeTopicIds = null) => new(
        id,
        "new-audio.mp3",
        "New conversation",
        "New explanation",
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

    [Fact]
    public async Task Handle_EntityNotFound_ReturnsNotFound()
    {
        // Arrange
        var command = ValidCommand();
        _repo.Setup(r => r.FirstOrDefaultAsync(
                It.IsAny<GetToeicConversationPart3ByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ToeicConversationPart3?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsNotFound().ShouldBeTrue();
        _repo.Verify(r => r.UpdateAsync(It.IsAny<ToeicConversationPart3>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithKnowledgeTopicIds_ClearsOldAndAddsNew()
    {
        // Arrange
        var entity = CreateEntityWithId(1);
        entity.KnowledgeLinks.Add(new ToeicPart3Knowledge(entity.Id, KnowledgeTopicId.From(99)));
        entity.KnowledgeLinks.Add(new ToeicPart3Knowledge(entity.Id, KnowledgeTopicId.From(88)));

        _repo.Setup(r => r.FirstOrDefaultAsync(
                It.IsAny<GetToeicConversationPart3ByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
        _tagRepo.Setup(r => r.GetByIdAsync(TagId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Tag("Tag1"));
        _knowledgeTopicRepo.Setup(r => r.GetByIdAsync(KnowledgeTopicId.From(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic1"));
        _knowledgeTopicRepo.Setup(r => r.GetByIdAsync(KnowledgeTopicId.From(2), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic2"));

        var command = ValidCommand(knowledgeTopicIds: [1, 2]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _repo.Verify(r => r.UpdateAsync(
            It.Is<ToeicConversationPart3>(e =>
                e.KnowledgeLinks.Count == 2 &&
                e.KnowledgeLinks.All(k => k.ToeicConversationPart3Id == entity.Id) &&
                e.KnowledgeLinks.Any(k => k.KnowledgeTopicId == KnowledgeTopicId.From(1)) &&
                e.KnowledgeLinks.Any(k => k.KnowledgeTopicId == KnowledgeTopicId.From(2))),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_ClearsAllKnowledgeLinks()
    {
        // Arrange
        var entity = CreateEntityWithId(1);
        entity.KnowledgeLinks.Add(new ToeicPart3Knowledge(entity.Id, KnowledgeTopicId.From(99)));
        entity.KnowledgeLinks.Add(new ToeicPart3Knowledge(entity.Id, KnowledgeTopicId.From(88)));

        _repo.Setup(r => r.FirstOrDefaultAsync(
                It.IsAny<GetToeicConversationPart3ByIdSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var command = ValidCommand(id: 1, knowledgeTopicIds: []) with { TagIds = [] };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _repo.Verify(r => r.UpdateAsync(
            It.Is<ToeicConversationPart3>(e => e.KnowledgeLinks.Count == 0),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
