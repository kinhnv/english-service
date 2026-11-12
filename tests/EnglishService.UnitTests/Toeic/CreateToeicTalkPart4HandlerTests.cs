using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part4;

namespace EnglishService.UnitTests.Toeic;

public class CreateToeicTalkPart4HandlerTests
{
    private readonly IRepository<ToeicTalkPart4> _repository = Substitute.For<IRepository<ToeicTalkPart4>>();
    private readonly IReadRepository<KnowledgeTopic> _knowledgeTopicRepo = Substitute.For<IReadRepository<KnowledgeTopic>>();
    private readonly CreateToeicTalkPart4Handler _handler;

    public CreateToeicTalkPart4HandlerTests()
    {
        _handler = new CreateToeicTalkPart4Handler(_repository, _knowledgeTopicRepo);
        var nextId = 1;
        _repository.AddAsync(Arg.Any<ToeicTalkPart4>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var talk = ci.Arg<ToeicTalkPart4>();
                talk.GetType().BaseType!.GetProperty("Id")!.SetValue(talk, ToeicTalkPart4Id.From(nextId++));
                return talk;
            });
    }

    private static AnswerPart4Input A(string text, bool correct) => new(text, correct);

    private static QuestionPart4Input Q(int order, string text, params AnswerPart4Input[] answers) =>
        new(order, text, null, answers);

    private static readonly AnswerPart4Input[] FourAnswers = [A("A", false), A("B", true), A("C", false), A("D", false)];
    private static readonly QuestionPart4Input[] ThreeQuestions =
        [Q(1, "Q1", FourAnswers), Q(2, "Q2", FourAnswers), Q(3, "Q3", FourAnswers)];

    [Fact]
    public async Task Handle_WithKnowledgeTopicIds_AddsKnowledgeLinks()
    {
        // Arrange
        var command = new CreateToeicTalkPart4Command(
            "audio.mp3", "Talk text", null, [], [1, 2], ThreeQuestions);

        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(1), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic1"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(2), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic2"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repository.Received(1).AddAsync(
            Arg.Is<ToeicTalkPart4>(t => t.KnowledgeLinks.Count == 2),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_KnowledgeTopicNotFound_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicTalkPart4Command(
            "audio.mp3", "Talk text", null, [], [99], ThreeQuestions);

        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(99), Arg.Any<CancellationToken>())
            .Returns((KnowledgeTopic?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("KnowledgeTopic not found: 99"));
        await _repository.DidNotReceive().AddAsync(Arg.Any<ToeicTalkPart4>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_NoKnowledgeLinks()
    {
        // Arrange
        var command = new CreateToeicTalkPart4Command(
            "audio.mp3", "Talk text", null, [], [], ThreeQuestions);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repository.Received(1).AddAsync(
            Arg.Is<ToeicTalkPart4>(t => t.KnowledgeLinks.Count == 0),
            Arg.Any<CancellationToken>());
    }
}
