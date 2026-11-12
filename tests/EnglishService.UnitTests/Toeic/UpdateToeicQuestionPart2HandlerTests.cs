using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part2;

namespace EnglishService.UnitTests.Toeic;

public class UpdateToeicQuestionPart2HandlerTests
{
    private readonly IRepository<ToeicQuestionPart2> _repository = Substitute.For<IRepository<ToeicQuestionPart2>>();
    private readonly UpdateToeicQuestionPart2Handler _handler;

    public UpdateToeicQuestionPart2HandlerTests()
    {
        _handler = new UpdateToeicQuestionPart2Handler(_repository);
    }

    private static UpdateToeicPart2AnswerDto A(int? id, string text, bool correct) => new(id, text, correct);

    private static ToeicQuestionPart2 CreateEntityWithId(int id)
    {
        var entity = new ToeicQuestionPart2("old.mp3", "Old question?", "Old explanation");
        typeof(EntityBase<ToeicQuestionPart2, ToeicQuestionPart2Id>)
            .GetProperty("Id")!
            .SetValue(entity, ToeicQuestionPart2Id.From(id));
        return entity;
    }

    private static UpdateToeicQuestionPart2Command MakeValidCommand(int id = 1, int[]? knowledgeTopicIds = null) => new(
        id,
        "new-audio.mp3",
        "Where is the station?",
        "Listen for location.",
        [1, 2],
        knowledgeTopicIds ?? [],
        [A(null, "At the library.", false), A(null, "Next to the bank.", true), A(null, "By the river.", false)]);

    [Fact]
    public async Task Handle_EntityExistsWith3Answers1Correct_ReturnsSuccess()
    {
        // Arrange
        var command = MakeValidCommand();
        _repository.FirstOrDefaultAsync(Arg.Any<GetToeicQuestionPart2ByIdWithAnswersAndTagsSpec>(), Arg.Any<CancellationToken>())
            .Returns(CreateEntityWithId(1));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repository.Received(1).UpdateAsync(
            Arg.Is<ToeicQuestionPart2>(q =>
                q.QuestionText == command.QuestionText
                && q.AudioUrl == command.AudioUrl
                && q.Explanation == command.Explanation
                && q.Answers.Count == 3
                && q.Answers.Count(a => a.IsCorrect) == 1
                && q.ToeicQuestionPart2Tags.Count == 2),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_EntityNotFound_ReturnsNotFound()
    {
        // Arrange
        var command = MakeValidCommand();
        _repository.FirstOrDefaultAsync(Arg.Any<GetToeicQuestionPart2ByIdWithAnswersAndTagsSpec>(), Arg.Any<CancellationToken>())
            .Returns((ToeicQuestionPart2?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.IsNotFound().ShouldBeTrue();
        await _repository.DidNotReceive().UpdateAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithOnly2Answers_ReturnsInvalid()
    {
        // Arrange
        var command = new UpdateToeicQuestionPart2Command(
            1, null, "Question?", null, [], [],
            [A(null, "A", false), A(null, "B", true)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 3 answers"));
        await _repository.DidNotReceive().UpdateAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_With4Answers_ReturnsInvalid()
    {
        // Arrange
        var command = new UpdateToeicQuestionPart2Command(
            1, null, "Question?", null, [], [],
            [A(null, "A", false), A(null, "B", true), A(null, "C", false), A(null, "D", false)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 3 answers"));
        await _repository.DidNotReceive().UpdateAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNoCorrectAnswer_ReturnsInvalid()
    {
        // Arrange
        var command = new UpdateToeicQuestionPart2Command(
            1, null, "Question?", null, [], [],
            [A(null, "A", false), A(null, "B", false), A(null, "C", false)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 1 correct"));
        await _repository.DidNotReceive().UpdateAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_With2CorrectAnswers_ReturnsInvalid()
    {
        // Arrange
        var command = new UpdateToeicQuestionPart2Command(
            1, null, "Question?", null, [], [],
            [A(null, "A", true), A(null, "B", true), A(null, "C", false)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 1 correct"));
        await _repository.DidNotReceive().UpdateAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNewKnowledgeTopicIds_ClearsOldAndAddsNew()
    {
        // Arrange
        var entity = CreateEntityWithId(1);
        entity.KnowledgeLinks.Add(new ToeicPart2Knowledge(KnowledgeTopicId.From(99)));
        entity.KnowledgeLinks.Add(new ToeicPart2Knowledge(KnowledgeTopicId.From(88)));
        _repository.FirstOrDefaultAsync(Arg.Any<GetToeicQuestionPart2ByIdWithAnswersAndTagsSpec>(), Arg.Any<CancellationToken>())
            .Returns(entity);

        var command = MakeValidCommand(knowledgeTopicIds: [1, 2]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repository.Received(1).UpdateAsync(
            Arg.Is<ToeicQuestionPart2>(q =>
                q.KnowledgeLinks.Count == 2 &&
                q.KnowledgeLinks.Any(k => k.KnowledgeTopicId == KnowledgeTopicId.From(1)) &&
                q.KnowledgeLinks.Any(k => k.KnowledgeTopicId == KnowledgeTopicId.From(2))),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_ClearsAllKnowledgeLinks()
    {
        // Arrange
        var entity = CreateEntityWithId(1);
        entity.KnowledgeLinks.Add(new ToeicPart2Knowledge(KnowledgeTopicId.From(99)));
        entity.KnowledgeLinks.Add(new ToeicPart2Knowledge(KnowledgeTopicId.From(88)));
        _repository.FirstOrDefaultAsync(Arg.Any<GetToeicQuestionPart2ByIdWithAnswersAndTagsSpec>(), Arg.Any<CancellationToken>())
            .Returns(entity);

        var command = MakeValidCommand(knowledgeTopicIds: []);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repository.Received(1).UpdateAsync(
            Arg.Is<ToeicQuestionPart2>(q => q.KnowledgeLinks.Count == 0),
            Arg.Any<CancellationToken>());
    }
}
