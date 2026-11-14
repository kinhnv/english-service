using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part4;

namespace EnglishService.UnitTests.Toeic;

public class UpdateToeicTalkPart4HandlerTests
{
    private readonly IRepository<ToeicTalkPart4> _repo = Substitute.For<IRepository<ToeicTalkPart4>>();
    private readonly UpdateToeicTalkPart4Handler _handler;

    public UpdateToeicTalkPart4HandlerTests()
    {
        _handler = new UpdateToeicTalkPart4Handler(_repo, Substitute.For<EnglishService.UseCases.Common.IToeicHistory>());
    }

    private static ToeicTalkPart4 CreateTalkWithId(int id)
    {
        var talk = new ToeicTalkPart4("audio.mp3", "Original talk text", "Explanation");
        talk.GetType().BaseType!.GetProperty("Id")!.SetValue(talk, ToeicTalkPart4Id.From(id));
        return talk;
    }

    private static ToeicTalkPart4 CreateTalkWithKnowledgeLinks(int id, params int[] knowledgeTopicIds)
    {
        var talk = CreateTalkWithId(id);
        foreach (var ktId in knowledgeTopicIds)
            talk.KnowledgeLinks.Add(new ToeicPart4Knowledge(KnowledgeTopicId.From(ktId)));
        return talk;
    }

    private static UpdateToeicTalkPart4Command MakeCommand(int id, params int[] knowledgeTopicIds)
    {
        return new UpdateToeicTalkPart4Command(
            id,
            "updated.mp3",
            "Updated talk text",
            "Updated explanation",
            [],
            knowledgeTopicIds,
            Enumerable.Range(1, 3).Select(i => new QuestionPart4Input(
                i,
                $"Question {i}",
                null,
                [
                    new AnswerPart4Input("A", false),
                    new AnswerPart4Input("B", true),
                    new AnswerPart4Input("C", false),
                    new AnswerPart4Input("D", false),
                ]
            ))
        );
    }

    [Fact]
    public async Task Handle_OldKnowledgeLinksClearedOnUpdate_OnlyNewLinksRemain()
    {
        // Arrange
        var talk = CreateTalkWithKnowledgeLinks(1, 99, 100);
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicTalkPart4ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns(talk);
        var command = MakeCommand(1, 1, 2);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repo.Received(1).UpdateAsync(
            Arg.Is<ToeicTalkPart4>(t =>
                t.KnowledgeLinks.Count == 2 &&
                t.KnowledgeLinks.Any(k => k.KnowledgeTopicId == KnowledgeTopicId.From(1)) &&
                t.KnowledgeLinks.Any(k => k.KnowledgeTopicId == KnowledgeTopicId.From(2))),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NewKnowledgeTopicIds_AddsKnowledgeLinks()
    {
        // Arrange
        var talk = CreateTalkWithId(1);
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicTalkPart4ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns(talk);
        var command = MakeCommand(1, 1, 2, 3);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _repo.Received(1).UpdateAsync(
            Arg.Is<ToeicTalkPart4>(t => t.KnowledgeLinks.Count == 3),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_EntityNotFound_ReturnsNotFound()
    {
        // Arrange
        _repo.FirstOrDefaultAsync(Arg.Any<GetToeicTalkPart4ByIdSpec>(), Arg.Any<CancellationToken>())
            .Returns((ToeicTalkPart4?)null);
        var command = MakeCommand(999, 1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Status.ShouldBe(ResultStatus.NotFound);
        await _repo.DidNotReceive().UpdateAsync(Arg.Any<ToeicTalkPart4>(), Arg.Any<CancellationToken>());
    }
}
