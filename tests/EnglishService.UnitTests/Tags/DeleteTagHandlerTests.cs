using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.DictionaryWordAggregate.Specifications;

namespace EnglishService.UnitTests.Tags;

public class DeleteTagHandlerTests
{
    private readonly IRepository<Tag> _mockRepo = Substitute.For<IRepository<Tag>>();
    private readonly IReadRepository<DictionaryWord> _mockWordRepo = Substitute.For<IReadRepository<DictionaryWord>>();
    private readonly IReadRepository<ToeicQuestionPart1> _mockPart1Repo = Substitute.For<IReadRepository<ToeicQuestionPart1>>();
    private readonly IReadRepository<ToeicQuestionPart2> _mockPart2Repo = Substitute.For<IReadRepository<ToeicQuestionPart2>>();
    private readonly IReadRepository<ToeicConversationPart3> _mockPart3Repo = Substitute.For<IReadRepository<ToeicConversationPart3>>();
    private readonly IReadRepository<ToeicTalkPart4> _mockPart4Repo = Substitute.For<IReadRepository<ToeicTalkPart4>>();
    private readonly IReadRepository<ToeicQuestionPart5> _mockPart5Repo = Substitute.For<IReadRepository<ToeicQuestionPart5>>();
    private readonly IReadRepository<ToeicPassagePart6> _mockPart6Repo = Substitute.For<IReadRepository<ToeicPassagePart6>>();
    private readonly IReadRepository<ToeicPassageSetPart7> _mockPart7Repo = Substitute.For<IReadRepository<ToeicPassageSetPart7>>();
    private readonly IReadRepository<ToeicSession> _mockSessionRepo = Substitute.For<IReadRepository<ToeicSession>>();
    private readonly DeleteTagHandler _handler;

    public DeleteTagHandlerTests()
    {
        _handler = new DeleteTagHandler(
            _mockRepo, _mockWordRepo, _mockPart1Repo, _mockPart2Repo, _mockPart3Repo,
            _mockPart4Repo, _mockPart5Repo, _mockPart6Repo, _mockPart7Repo, _mockSessionRepo);
    }

    [Fact]
    public async Task Handle_WithTagInUseByDictionaryWord_ReturnsConflict()
    {
        // Arrange
        _mockWordRepo.AnyAsync(Arg.Any<DictionaryWordsByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        var command = new DeleteTagCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTagInUseByPart3Conversation_ReturnsConflict()
    {
        // Arrange
        _mockPart3Repo.AnyAsync(Arg.Any<ToeicConversationPart3sByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        var command = new DeleteTagCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTagInUseByPart4Talk_ReturnsConflict()
    {
        // Arrange
        _mockPart4Repo.AnyAsync(Arg.Any<ToeicTalkPart4sByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        var command = new DeleteTagCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTagInUseByPart5Question_ReturnsConflict()
    {
        // Arrange
        _mockPart5Repo.AnyAsync(Arg.Any<ToeicQuestionPart5sByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        var command = new DeleteTagCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTagInUseByPart6Passage_ReturnsConflict()
    {
        // Arrange
        _mockPart6Repo.AnyAsync(Arg.Any<ToeicPassagePart6sByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        var command = new DeleteTagCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTagInUseByPart7PassageSet_ReturnsConflict()
    {
        // Arrange
        _mockPart7Repo.AnyAsync(Arg.Any<ToeicPassageSetPart7sByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        var command = new DeleteTagCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTagInUseBySession_ReturnsConflict()
    {
        // Arrange
        _mockSessionRepo.AnyAsync(Arg.Any<ToeicSessionsByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        var command = new DeleteTagCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTagInUseAndForce_DeletesAndReturnsSuccess()
    {
        // Arrange
        _mockPart5Repo.AnyAsync(Arg.Any<ToeicQuestionPart5sByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        _mockRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Test Tag"));
        var command = new DeleteTagCommand(1, Force: true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _mockRepo.Received(1).DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithUnusedTag_DeletesAndReturnsSuccess()
    {
        // Arrange
        _mockRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Test Tag"));
        var command = new DeleteTagCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _mockRepo.Received(1).DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistentTag_ReturnsNotFound()
    {
        // Arrange
        _mockRepo.GetByIdAsync(TagId.From(99), Arg.Any<CancellationToken>()).Returns((Tag?)null);
        var command = new DeleteTagCommand(99);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsNotFound().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }
}
