using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.UnitTests.Toeic;

public class UpdateToeicQuestionPart5HandlerTests
{
    private readonly IRepository<ToeicQuestionPart5> _repo = Substitute.For<IRepository<ToeicQuestionPart5>>();
    private readonly UpdateToeicQuestionPart5Handler _handler;

    public UpdateToeicQuestionPart5HandlerTests()
    {
        _handler = new UpdateToeicQuestionPart5Handler(_repo);
    }

    private static ToeicQuestionPart5 CreateToeicQuestionPart5WithId(int id, string text, string? explanation)
    {
        var question = new ToeicQuestionPart5(text, explanation);
        question.GetType().BaseType!.GetProperty("Id")!.SetValue(question, ToeicQuestionPart5Id.From(id));
        return question;
    }

    [Fact]
    public async Task Handle_WithValidData_UpdatesQuestionAndReturnsSuccess()
    {
        // Arrange
        var question = CreateToeicQuestionPart5WithId(1, "What is 2+2?", "Basic math");
        var command = new UpdateToeicQuestionPart5Command(
            1,
            "What is 3+3?",
            "Still basic math",
            TagIds: [],
            KnowledgeTopicIds: [],
            Answers:
            [
                new AnswerInput("5", false),
                new AnswerInput("6", true),
                new AnswerInput("7", false),
                new AnswerInput("8", false),
            ]);

        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicQuestionPart5>>(), Arg.Any<CancellationToken>())
            .Returns(question);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        question.Text.ShouldBe("What is 3+3?");
        await _repo.Received(1).UpdateAsync(question, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithWrongAnswerCount_ReturnsInvalid()
    {
        // Arrange — 2 answers (too few)
        var command = new UpdateToeicQuestionPart5Command(
            1,
            "What is 2+2?",
            null,
            TagIds: [],
            KnowledgeTopicIds: [],
            Answers:
            [
                new AnswerInput("3", false),
                new AnswerInput("4", true),
            ]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 4 answers"));
        await _repo.DidNotReceive().UpdateAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistentQuestion_ReturnsNotFound()
    {
        // Arrange
        var command = new UpdateToeicQuestionPart5Command(
            999,
            "What is 2+2?",
            null,
            TagIds: [],
            KnowledgeTopicIds: [],
            Answers:
            [
                new AnswerInput("3", false),
                new AnswerInput("4", true),
                new AnswerInput("5", false),
                new AnswerInput("6", false),
            ]);

        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicQuestionPart5>>(), Arg.Any<CancellationToken>())
            .Returns((ToeicQuestionPart5?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Status.ShouldBe(Ardalis.Result.ResultStatus.NotFound);
        await _repo.DidNotReceive().UpdateAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_ClearsExistingKnowledgeLinks()
    {
        // Arrange
        var question = CreateToeicQuestionPart5WithId(1, "Original text", null);
        question.KnowledgeLinks.Add(new ToeicQuestionPart5Knowledge(KnowledgeTopicId.From(10)));
        question.KnowledgeLinks.Add(new ToeicQuestionPart5Knowledge(KnowledgeTopicId.From(20)));

        var command = new UpdateToeicQuestionPart5Command(
            1,
            "Updated text",
            null,
            [],
            KnowledgeTopicIds: [],
            [
                new AnswerInput("A", false),
                new AnswerInput("B", true),
                new AnswerInput("C", false),
                new AnswerInput("D", false),
            ]);

        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicQuestionPart5>>(), Arg.Any<CancellationToken>())
            .Returns(question);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        question.KnowledgeLinks.ShouldBeEmpty();
        await _repo.Received(1).UpdateAsync(question, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithKnowledgeTopicIds_AddsNewKnowledgeLinks()
    {
        // Arrange
        var question = CreateToeicQuestionPart5WithId(1, "Original text", null);

        var command = new UpdateToeicQuestionPart5Command(
            1,
            "Updated text",
            null,
            [],
            KnowledgeTopicIds: [10, 20],
            [
                new AnswerInput("A", false),
                new AnswerInput("B", true),
                new AnswerInput("C", false),
                new AnswerInput("D", false),
            ]);

        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicQuestionPart5>>(), Arg.Any<CancellationToken>())
            .Returns(question);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        question.KnowledgeLinks.Select(k => k.KnowledgeTopicId.Value)
            .ShouldBe([10, 20]);
        await _repo.Received(1).UpdateAsync(question, Arg.Any<CancellationToken>());
    }
}
