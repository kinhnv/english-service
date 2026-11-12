using EnglishService.UseCases.Toeic;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.UnitTests.Toeic;

public class GetRandomToeicQuestionPart5sHandlerTests
{
    private readonly IGetRandomToeicQuestionPart5sService _service = Substitute.For<IGetRandomToeicQuestionPart5sService>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();
    private readonly GetRandomToeicQuestionPart5sHandler _handler;

    public GetRandomToeicQuestionPart5sHandlerTests()
    {
        _currentUserService.GetCurrentUserIdAsync(Arg.Any<CancellationToken>()).Returns(UserId.From(1));
        _handler = new GetRandomToeicQuestionPart5sHandler(_service, _currentUserService);
    }

    private void SetupService(IEnumerable<ToeicQuestionPart5WithAnswersDto> dtos) =>
        _service.GetRandomAsync(UserId.From(1), Array.Empty<int>(), default(int), default(CancellationToken))
            .ReturnsForAnyArgs(dtos);

    private static ToeicQuestionPart5WithAnswersDto MakeDto(int id, string text = "Q")
    {
        return new ToeicQuestionPart5WithAnswersDto(
            id,
            text,
            null,
            [new QuestionTagRefDto(1, "Tag1")],
            [
                new ToeicAnswerDto(1, "A1", true),
                new ToeicAnswerDto(2, "A2", false),
                new ToeicAnswerDto(3, "A3", false),
                new ToeicAnswerDto(4, "A4", false),
            ],
            []);
    }

    [Fact]
    public async Task Handle_WithCountAbove100_ClampsTo100()
    {
        // Arrange
        var query = new GetRandomToeicQuestionPart5sQuery([], 200);
        var dtos = Enumerable.Range(1, 100).Select(i => MakeDto(i));
        SetupService(dtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Count().ShouldBeLessThanOrEqualTo(100);
        var calls = _service.ReceivedCalls().ToList();
        calls.Count.ShouldBe(1);
        ((int)calls[0].GetArguments()[2]!).ShouldBe(100);
    }

    [Fact]
    public async Task Handle_WithTagIds_PassesTagIdsToService()
    {
        // Arrange
        var tagIds = new[] { 1, 3, 5 };
        var query = new GetRandomToeicQuestionPart5sQuery(tagIds, 10);
        var dtos = new[] { MakeDto(1, "What is C#?") };
        SetupService(dtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var calls = _service.ReceivedCalls().ToList();
        calls.Count.ShouldBe(1);
        var passedTagIds = (int[])calls[0].GetArguments()[1]!;
        passedTagIds.ShouldBe(tagIds);
    }

    [Fact]
    public async Task Handle_ReturnsQuestionsWithAnswers()
    {
        // Arrange
        var dto1 = MakeDto(1, "Question 1");
        var dto2 = MakeDto(2, "Question 2");
        var query = new GetRandomToeicQuestionPart5sQuery([], 10);
        SetupService(new[] { dto1, dto2 });

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var questions = result.Value.ToList();
        questions.Count.ShouldBe(2);
        questions.ShouldAllBe(q => q.Answers.Any());
    }
}
