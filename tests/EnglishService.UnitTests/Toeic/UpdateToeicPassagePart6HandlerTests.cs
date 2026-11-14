using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part6;

namespace EnglishService.UnitTests.Toeic;

public class UpdateToeicPassagePart6HandlerTests
{
    private readonly IRepository<ToeicPassagePart6> _repo = Substitute.For<IRepository<ToeicPassagePart6>>();
    private readonly UpdateToeicPassagePart6Handler _handler;

    public UpdateToeicPassagePart6HandlerTests()
    {
        _handler = new UpdateToeicPassagePart6Handler(_repo, Substitute.For<EnglishService.UseCases.Common.IToeicHistory>());
    }

    private static ToeicPassagePart6 CreatePassageWithId(int id)
    {
        var passage = new ToeicPassagePart6("Title", "A _____ B _____ C _____ D _____.", "Explanation");
        passage.GetType().BaseType!.GetProperty("Id")!.SetValue(passage, ToeicPassagePart6Id.From(id));
        return passage;
    }

    private static UpdateToeicPassagePart6Command MakeValidCommand(int id = 1)
    {
        return new UpdateToeicPassagePart6Command(
            id,
            "Updated Title",
            "A _____ B _____ C _____ D _____.",
            "Updated explanation",
            [1, 2],
            [],
            Enumerable.Range(0, 4).Select(i => new QuestionPart6Input(
                i,
                $"Explanation {i}",
                [
                    new AnswerPart6Input("A", true),
                    new AnswerPart6Input("B", false),
                ]
            ))
        );
    }

    [Fact]
    public async Task Handle_ExistingPassageWithValid4Blanks_ReturnsSuccess()
    {
        // Arrange
        var passage = CreatePassageWithId(1);
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicPassagePart6ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns(passage);
        var command = MakeValidCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repo.Received(1).UpdateAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NonExistingPassage_ReturnsNotFound()
    {
        // Arrange
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicPassagePart6ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns((ToeicPassagePart6?)null);
        var command = MakeValidCommand(999);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Status.ShouldBe(ResultStatus.NotFound);
        await _repo.DidNotReceive().UpdateAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PassageTextWithTooFewBlanks_ReturnsInvalid()
    {
        // Arrange
        var passage = CreatePassageWithId(1);
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicPassagePart6ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns(passage);
        var command = new UpdateToeicPassagePart6Command(
            1,
            "Title",
            "Only _____ blank.",
            null,
            [],
            [],
            []
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 4"));
        await _repo.DidNotReceive().UpdateAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PassageTextWithTooManyBlanks_ReturnsInvalid()
    {
        // Arrange
        var passage = CreatePassageWithId(1);
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicPassagePart6ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns(passage);
        var command = new UpdateToeicPassagePart6Command(
            1,
            "Title",
            "_____ _____ _____ _____ _____ extra.",
            null,
            [],
            [],
            []
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("exactly 4"));
        await _repo.DidNotReceive().UpdateAsync(Arg.Any<ToeicPassagePart6>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithKnowledgeTopicIds_ClearsOldAndAddsNewLinks()
    {
        // Arrange
        var passage = CreatePassageWithId(1);
        passage.KnowledgeLinks.Add(new ToeicPart6Knowledge(ToeicPassagePart6Id.From(1), KnowledgeTopicId.From(99)));
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicPassagePart6ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns(passage);
        var command = new UpdateToeicPassagePart6Command(
            1, "Title", "A _____ B _____ C _____ D _____.", null, [], [10, 20],
            Enumerable.Range(0, 4).Select(i => new QuestionPart6Input(
                i, null,
                [new AnswerPart6Input("A", true), new AnswerPart6Input("B", false)])));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        passage.KnowledgeLinks.ShouldContain(kl => kl.KnowledgeTopicId == KnowledgeTopicId.From(10));
        passage.KnowledgeLinks.ShouldContain(kl => kl.KnowledgeTopicId == KnowledgeTopicId.From(20));
        passage.KnowledgeLinks.ShouldNotContain(kl => kl.KnowledgeTopicId == KnowledgeTopicId.From(99));
        await _repo.Received(1).UpdateAsync(passage, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithEmptyKnowledgeTopicIds_ClearsAllLinks()
    {
        // Arrange
        var passage = CreatePassageWithId(1);
        passage.KnowledgeLinks.Add(new ToeicPart6Knowledge(ToeicPassagePart6Id.From(1), KnowledgeTopicId.From(99)));
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicPassagePart6ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns(passage);
        var command = MakeValidCommand(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        passage.KnowledgeLinks.ShouldBeEmpty();
        await _repo.Received(1).UpdateAsync(passage, Arg.Any<CancellationToken>());
    }
}