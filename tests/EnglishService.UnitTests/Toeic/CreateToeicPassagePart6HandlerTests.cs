using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part6;

namespace EnglishService.UnitTests.Toeic;

public class CreateToeicPassagePart6HandlerTests
{
    private readonly IRepository<ToeicPassagePart6> _repo = Substitute.For<IRepository<ToeicPassagePart6>>();
    private readonly IReadRepository<KnowledgeTopic> _knowledgeTopicRepo = Substitute.For<IReadRepository<KnowledgeTopic>>();
    private readonly CreateToeicPassagePart6Handler _handler;

    public CreateToeicPassagePart6HandlerTests()
    {
        _handler = new CreateToeicPassagePart6Handler(_repo, _knowledgeTopicRepo);
    }

    private static ToeicPassagePart6 CreatePassageWithId(int id)
    {
        var passage = new ToeicPassagePart6("Title", "Text with _____ and _____ and _____ and _____.", null);
        passage.GetType().BaseType!.GetProperty("Id")!.SetValue(passage, ToeicPassagePart6Id.From(id));
        return passage;
    }

    private static CreateToeicPassagePart6Command MakeValidCommand()
    {
        return new CreateToeicPassagePart6Command(
            "Test Passage",
            "A _____ B _____ C _____ D _____.",
            "Overall explanation",
            [1, 2],
            [],
            Enumerable.Range(0, 4).Select(i => new QuestionPart6Input(
                i,
                $"Explanation {i}",
                [
                    new AnswerPart6Input("A", true),
                    new AnswerPart6Input("B", false),
                    new AnswerPart6Input("C", false),
                    new AnswerPart6Input("D", false),
                ]
            )));
    }

    [Fact]
    public async Task Handle_WithValid4Blanks4Questions_ReturnsSuccess()
    {
        // Arrange
        var command = MakeValidCommand();
        _repo.AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var p = ci.Arg<ToeicPassagePart6>();
                p.GetType().BaseType!.GetProperty("Id")!.SetValue(p, ToeicPassagePart6Id.From(1));
                return p;
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(ToeicPassagePart6Id.From(1));
        await _repo.Received(1).AddAsync(
            Arg.Is<ToeicPassagePart6>(p => p.PassageText == command.PassageText),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTooFewBlanks_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicPassagePart6Command(
            "Test",
            "Only _____ blanks.",  // 1 blank
            null,
            [],
            [],
            []);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 4"));
        await _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithTooManyBlanks_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicPassagePart6Command(
            "Test",
            "_____ _____ _____ _____ _____ _____.",
            null,
            [],
            [],
            []);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 4"));
        await _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithKnowledgeTopicIds_AddsKnowledgeLinks()
    {
        // Arrange
        var command = new CreateToeicPassagePart6Command(
            "Test", "_____ and _____ and _____ and _____.", null, [], [1, 2],
            Enumerable.Range(0, 4).Select(i => new QuestionPart6Input(
                i, null,
                [new AnswerPart6Input("A", true), new AnswerPart6Input("B", false),
                 new AnswerPart6Input("C", false), new AnswerPart6Input("D", false)])));

        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(1), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic1"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(2), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic2"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repo.Received(1).AddAsync(
            Arg.Is<ToeicPassagePart6>(p => p.KnowledgeLinks.Count == 2),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_KnowledgeTopicNotFound_ReturnsInvalid()
    {
        // Arrange
        var command = new CreateToeicPassagePart6Command(
            "Test", "_____ and _____ and _____ and _____.", null, [], [99],
            Enumerable.Range(0, 4).Select(i => new QuestionPart6Input(
                i, null,
                [new AnswerPart6Input("A", true), new AnswerPart6Input("B", false),
                 new AnswerPart6Input("C", false), new AnswerPart6Input("D", false)])));

        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(99), Arg.Any<CancellationToken>())
            .Returns((KnowledgeTopic?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("KnowledgeTopic not found: 99"));
        await _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_NoKnowledgeLinks()
    {
        // Arrange
        var command = MakeValidCommand();

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repo.Received(1).AddAsync(
            Arg.Is<ToeicPassagePart6>(p => p.KnowledgeLinks.Count == 0),
            Arg.Any<CancellationToken>());
    }
}
