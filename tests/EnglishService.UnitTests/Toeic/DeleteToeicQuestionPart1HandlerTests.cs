namespace EnglishService.UnitTests.Toeic;

public class DeleteToeicQuestionPart1HandlerTests
{
    private readonly IRepository<ToeicQuestionPart1> _mockRepo = Substitute.For<IRepository<ToeicQuestionPart1>>();
    private readonly IReadRepository<ToeicSession> _mockSessionRepo = Substitute.For<IReadRepository<ToeicSession>>();
    private readonly DeleteToeicQuestionPart1Handler _handler;

    public DeleteToeicQuestionPart1HandlerTests()
    {
        _handler = new DeleteToeicQuestionPart1Handler(_mockRepo, _mockSessionRepo);
    }

    [Fact]
    public async Task Handle_WithQuestionInUseBySession_ReturnsConflict()
    {
        // Arrange
        _mockSessionRepo.AnyAsync(Arg.Any<ToeicSessionsByPart1QuestionIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        var command = new DeleteToeicQuestionPart1Command(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsConflict().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<ToeicQuestionPart1>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistentQuestion_ReturnsNotFound()
    {
        // Arrange
        _mockRepo.FirstOrDefaultAsync(Arg.Any<GetToeicQuestionPart1ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns((ToeicQuestionPart1?)null);
        var command = new DeleteToeicQuestionPart1Command(99);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsNotFound().ShouldBeTrue();
        await _mockRepo.DidNotReceive().DeleteAsync(Arg.Any<ToeicQuestionPart1>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithUnusedQuestion_DeletesAndReturnsSuccess()
    {
        // Arrange
        var question = new ToeicQuestionPart1("image.png", null, null);
        _mockRepo.FirstOrDefaultAsync(Arg.Any<GetToeicQuestionPart1ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns(question);
        var command = new DeleteToeicQuestionPart1Command(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _mockRepo.Received(1).DeleteAsync(question, Arg.Any<CancellationToken>());
    }
}
