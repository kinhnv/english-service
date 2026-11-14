using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Part7;

namespace EnglishService.UnitTests.Toeic;

public class UpdateToeicPassageSetPart7HandlerTests
{
    private readonly IRepository<ToeicPassageSetPart7> _repo = Substitute.For<IRepository<ToeicPassageSetPart7>>();
    private readonly UpdateToeicPassageSetPart7Handler _handler;

    public UpdateToeicPassageSetPart7HandlerTests()
    {
        _handler = new UpdateToeicPassageSetPart7Handler(_repo, Substitute.For<EnglishService.UseCases.Common.IToeicHistory>());
    }

    private static PassagePart7Input MakePassage(int order, string type = "Email")
        => new(order, type, null, $"Passage {order} text.");

    private static QuestionPart7Input MakeQuestion(int order, int answerCount = 4)
        => new(order, $"Q{order} text", null,
            Enumerable.Range(0, answerCount).Select(i => new AnswerPart7Input($"A{i}", i == 0)));

    private static UpdateToeicPassageSetPart7Command MakeCommand(int id, int[]? knowledgeTopicIds = null)
        => new(id, [MakePassage(0)], "Updated explanation", [], knowledgeTopicIds ?? [],
            Enumerable.Range(0, 2).Select(i => MakeQuestion(i)));

    private static ToeicPassageSetPart7 CreateExistingSet(int[]? existingKnowledgeIds = null)
    {
        var set = new ToeicPassageSetPart7(1, "Original explanation");
        set.Passages.Add(new ToeicPassagePart7(set.Id, 0, PassagePart7Type.Email, "Original title", "Original text"));
        foreach (var q in Enumerable.Range(0, 2))
        {
            var question = new ToeicQuestionPart7(set.Id, q, $"Q{q}", null);
            foreach (var a in Enumerable.Range(0, 4))
                question.Answers.Add(new ToeicPart7Answer(question.Id, $"A{a}", a == 0));
            set.Questions.Add(question);
        }
        if (existingKnowledgeIds != null)
        {
            foreach (var id in existingKnowledgeIds)
                set.KnowledgeLinks.Add(new ToeicPart7Knowledge(KnowledgeTopicId.From(id)));
        }
        return set;
    }

    [Fact]
    public async Task Handle_UpdateWithNewKnowledgeIds_OldLinksClearedAndNewOnesAdded()
    {
        var existingSet = CreateExistingSet([1, 2]);
        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicPassageSetPart7>>(), Arg.Any<CancellationToken>())
            .Returns(existingSet);

        ToeicPassageSetPart7? captured = null;
        _ = _repo.UpdateAsync(Arg.Do<ToeicPassageSetPart7>(s => captured = s), Arg.Any<CancellationToken>());

        var result = await _handler.Handle(MakeCommand(1, [3, 4]), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        captured.ShouldNotBeNull();
        captured!.KnowledgeLinks.Count.ShouldBe(2);
        captured.KnowledgeLinks.ShouldNotContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(1));
        captured.KnowledgeLinks.ShouldNotContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(2));
        captured.KnowledgeLinks.ShouldContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(3));
        captured.KnowledgeLinks.ShouldContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(4));
        _ = _repo.Received(1).UpdateAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NewKnowledgeTopicIds_AddsCorrectly()
    {
        var existingSet = CreateExistingSet();
        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicPassageSetPart7>>(), Arg.Any<CancellationToken>())
            .Returns(existingSet);

        ToeicPassageSetPart7? captured = null;
        _ = _repo.UpdateAsync(Arg.Do<ToeicPassageSetPart7>(s => captured = s), Arg.Any<CancellationToken>());

        var result = await _handler.Handle(MakeCommand(1, [10, 20, 30]), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        captured.ShouldNotBeNull();
        captured!.KnowledgeLinks.Count.ShouldBe(3);
        captured.KnowledgeLinks.ShouldContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(10));
        captured.KnowledgeLinks.ShouldContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(20));
        captured.KnowledgeLinks.ShouldContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(30));
    }

    [Fact]
    public async Task Handle_DuplicateKnowledgeTopicIds_AddsOnlyDistinct()
    {
        var existingSet = CreateExistingSet();
        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicPassageSetPart7>>(), Arg.Any<CancellationToken>())
            .Returns(existingSet);

        ToeicPassageSetPart7? captured = null;
        _ = _repo.UpdateAsync(Arg.Do<ToeicPassageSetPart7>(s => captured = s), Arg.Any<CancellationToken>());

        var result = await _handler.Handle(MakeCommand(1, [5, 5, 5]), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        captured.ShouldNotBeNull();
        captured!.KnowledgeLinks.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Handle_EmptyKnowledgeTopicIds_ClearsAllLinks()
    {
        var existingSet = CreateExistingSet([1, 2]);
        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicPassageSetPart7>>(), Arg.Any<CancellationToken>())
            .Returns(existingSet);

        ToeicPassageSetPart7? captured = null;
        _ = _repo.UpdateAsync(Arg.Do<ToeicPassageSetPart7>(s => captured = s), Arg.Any<CancellationToken>());

        var result = await _handler.Handle(MakeCommand(1, []), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        captured.ShouldNotBeNull();
        captured!.KnowledgeLinks.Count.ShouldBe(0);
    }

    [Fact]
    public async Task Handle_EntityNotFound_ReturnsNotFound()
    {
        _repo.FirstOrDefaultAsync(Arg.Any<ISpecification<ToeicPassageSetPart7>>(), Arg.Any<CancellationToken>())
            .Returns((ToeicPassageSetPart7?)null);

        var result = await _handler.Handle(MakeCommand(999), CancellationToken.None);

        result.IsNotFound().ShouldBeTrue();
        _ = _repo.DidNotReceive().UpdateAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }
}
