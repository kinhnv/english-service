using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part5;

namespace EnglishService.UnitTests.Toeic;

public class CreateToeicQuestionPart5HandlerTests
{
    private readonly IRepository<ToeicQuestionPart5> _questionRepo = Substitute.For<IRepository<ToeicQuestionPart5>>();
    private readonly IRepository<ToeicAnswer> _answerRepo = Substitute.For<IRepository<ToeicAnswer>>();
    private readonly IRepository<ToeicQuestionPart5Tag> _tagAssocRepo = Substitute.For<IRepository<ToeicQuestionPart5Tag>>();
    private readonly IRepository<Tag> _tagRepo = Substitute.For<IRepository<Tag>>();
    private readonly IReadRepository<KnowledgeTopic> _knowledgeTopicRepo = Substitute.For<IReadRepository<KnowledgeTopic>>();
    private readonly CreateToeicQuestionPart5Handler _handler;

    public CreateToeicQuestionPart5HandlerTests()
    {
        _handler = new CreateToeicQuestionPart5Handler(_questionRepo, _answerRepo, _tagAssocRepo, _tagRepo, _knowledgeTopicRepo);
    }

    private static ToeicQuestionPart5 CreateToeicQuestionPart5WithId(int id, string text, string? explanation)
    {
        var question = new ToeicQuestionPart5(text, explanation);
        question.GetType().BaseType!.GetProperty("Id")!.SetValue(question, ToeicQuestionPart5Id.From(id));
        return question;
    }

    [Fact]
    public async Task Handle_WithValid4Answers1Correct_CreatesQuestion()
    {
        // Arrange
        var command = new CreateToeicQuestionPart5Command(
            "What is 2+2?",
            "Basic math",
            [],
            [],
            new[]
            {
                new AnswerInput("3", false),
                new AnswerInput("4", true),
                new AnswerInput("5", false),
                new AnswerInput("6", false),
            });

        var created = CreateToeicQuestionPart5WithId(1, command.Text, command.Explanation);
        _questionRepo.AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>()).Returns(created);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(ToeicQuestionPart5Id.From(1));
        await _questionRepo.Received(1).AddAsync(
            Arg.Is<ToeicQuestionPart5>(q => q.Text == command.Text),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithWrongAnswerCount_ReturnsInvalid()
    {
        // Arrange — 2 answers (too few)
        var command = new CreateToeicQuestionPart5Command(
            "What is 2+2?",
            null,
            [],
            [],
            new[]
            {
                new AnswerInput("3", false),
                new AnswerInput("4", true),
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 4 answers"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithMultipleCorrectAnswers_ReturnsInvalid()
    {
        // Arrange — 4 answers with 2 correct
        var command = new CreateToeicQuestionPart5Command(
            "What is 2+2?",
            null,
            [],
            [],
            new[]
            {
                new AnswerInput("3", false),
                new AnswerInput("4", true),
                new AnswerInput("5", false),
                new AnswerInput("6", true),
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 1 correct"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNoCorrectAnswer_ReturnsInvalid()
    {
        // Arrange — 4 answers with 0 correct
        var command = new CreateToeicQuestionPart5Command(
            "What is 2+2?",
            null,
            [],
            [],
            new[]
            {
                new AnswerInput("3", false),
                new AnswerInput("4", false),
                new AnswerInput("5", false),
                new AnswerInput("6", false),
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 1 correct"));
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithValidKnowledgeTopicIds_AddsKnowledgeLinks()
    {
        // Arrange
        _tagRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Tag1"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(1), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic1"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(2), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic2"));

        _questionRepo.AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<ToeicQuestionPart5>());

        var command = new CreateToeicQuestionPart5Command(
            "What is 2+2?",
            null,
            [1],
            [1, 2],
            new[]
            {
                new AnswerInput("A", false),
                new AnswerInput("B", true),
                new AnswerInput("C", false),
                new AnswerInput("D", false),
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _questionRepo.Received(1).AddAsync(
            Arg.Is<ToeicQuestionPart5>(q => q.KnowledgeLinks.Count == 2),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_KnowledgeTopicNotFound_ReturnsInvalid()
    {
        // Arrange
        _tagRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Tag1"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(99), Arg.Any<CancellationToken>())
            .Returns((KnowledgeTopic?)null);

        var command = new CreateToeicQuestionPart5Command(
            "What is 2+2?",
            null,
            [1],
            [99],
            new[]
            {
                new AnswerInput("A", false),
                new AnswerInput("B", true),
                new AnswerInput("C", false),
                new AnswerInput("D", false),
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsInvalid().ShouldBeTrue();
        await _questionRepo.DidNotReceive().AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_NoKnowledgeLinks()
    {
        // Arrange
        _tagRepo.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(new Tag("Tag1"));

        _questionRepo.AddAsync(Arg.Any<ToeicQuestionPart5>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<ToeicQuestionPart5>());

        var command = new CreateToeicQuestionPart5Command(
            "What is 2+2?",
            null,
            [1],
            [],
            new[]
            {
                new AnswerInput("A", false),
                new AnswerInput("B", true),
                new AnswerInput("C", false),
                new AnswerInput("D", false),
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _questionRepo.Received(1).AddAsync(
            Arg.Is<ToeicQuestionPart5>(q => q.KnowledgeLinks.Count == 0),
            Arg.Any<CancellationToken>());
    }
}
