using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part2;

namespace EnglishService.UnitTests.Toeic;

public class CreateToeicQuestionPart2HandlerTests
{
    private readonly IRepository<ToeicQuestionPart2> _questionRepo = Substitute.For<IRepository<ToeicQuestionPart2>>();
    private readonly IReadRepository<Tag> _tagRepo = Substitute.For<IReadRepository<Tag>>();
    private readonly IReadRepository<KnowledgeTopic> _knowledgeTopicRepo = Substitute.For<IReadRepository<KnowledgeTopic>>();
    private readonly CreateToeicQuestionPart2Handler _handler;

    public CreateToeicQuestionPart2HandlerTests()
    {
        _handler = new CreateToeicQuestionPart2Handler(_questionRepo, _tagRepo, _knowledgeTopicRepo);
        var nextId = 1;
        _questionRepo.AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var q = ci.Arg<ToeicQuestionPart2>();
                q.GetType().BaseType!.GetProperty("Id")!.SetValue(q, ToeicQuestionPart2Id.From(nextId++));
                return q;
            });
    }

    private static CreateToeicPart2AnswerDto A(string text, bool correct) => new(text, correct);

    [Fact]
    public async Task Handle_With3Answers1Correct_CreatesQuestionAndReturnsId()
    {
        // Arrange
        var command = new CreateToeicQuestionPart2Command(
            "audio.mp3",
            "Where is the station?",
            "Listen for the location.",
            [1, 2],
            [],
            [A("At the library.", false), A("Next to the bank.", true), A("By the river.", false)]);

        _tagRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Grammar"));
        _tagRepo.GetByIdAsync(TagId.From(2), Arg.Any<CancellationToken>()).Returns(new Tag("Listening"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(ToeicQuestionPart2Id.From(1));
        await _questionRepo.Received(1).AddAsync(
            Arg.Is<ToeicQuestionPart2>(q => q.QuestionText == command.QuestionText && q.Answers.Count == 3 && q.ToeicQuestionPart2Tags.Count == 2),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithOnly2Answers_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicQuestionPart2Command(
            null,
            "Where is the station?",
            null,
            [],
            [],
            [A("At the library.", false), A("Next to the bank.", true)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 3 answers"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithMoreThan3Answers_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicQuestionPart2Command(
            null,
            "Where is the station?",
            null,
            [],
            [],
            [A("A", false), A("B", true), A("C", false), A("D", false)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 3 answers"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNoCorrectAnswer_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicQuestionPart2Command(
            null,
            "Where is the station?",
            null,
            [],
            [],
            [A("A", false), A("B", false), A("C", false)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 1 correct"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithMultipleCorrectAnswers_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicQuestionPart2Command(
            null,
            "Where is the station?",
            null,
            [],
            [],
            [A("A", true), A("B", true), A("C", false)]);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 1 correct"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_NoKnowledgeLinks()
    {
        // Arrange
        var command = new CreateToeicQuestionPart2Command(
            "audio.mp3",
            "Where is the station?",
            null,
            [1],
            [],
            [A("At the library.", false), A("Next to the bank.", true), A("By the river.", false)]);

        _tagRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Grammar"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _questionRepo.Received(1).AddAsync(
            Arg.Is<ToeicQuestionPart2>(q => q.KnowledgeLinks.Count == 0),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithKnowledgeTopicIds_AddsKnowledgeLinks()
    {
        // Arrange
        var command = new CreateToeicQuestionPart2Command(
            "audio.mp3",
            "Where is the station?",
            null,
            [1],
            [1, 2],
            [A("At the library.", false), A("Next to the bank.", true), A("By the river.", false)]);

        _tagRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Grammar"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(1), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic1"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(2), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic2"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _questionRepo.Received(1).AddAsync(
            Arg.Is<ToeicQuestionPart2>(q => q.KnowledgeLinks.Count == 2),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_KnowledgeTopicNotFound_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicQuestionPart2Command(
            "audio.mp3",
            "Where is the station?",
            null,
            [1],
            [99],
            [A("At the library.", false), A("Next to the bank.", true), A("By the river.", false)]);

        _tagRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Grammar"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(99), Arg.Any<CancellationToken>())
            .Returns((KnowledgeTopic?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("KnowledgeTopic not found: 99"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart2>(), Arg.Any<CancellationToken>());
    }
}
