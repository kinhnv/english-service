using EnglishService.Core.KnowledgeAggregate;

namespace EnglishService.UnitTests.Toeic;

public class CreateToeicPassageSetPart7HandlerTests
{
    private readonly IRepository<ToeicPassageSetPart7> _repo = Substitute.For<IRepository<ToeicPassageSetPart7>>();
    private readonly IReadRepository<KnowledgeTopic> _knowledgeTopicRepo = Substitute.For<IReadRepository<KnowledgeTopic>>();
    private readonly CreateToeicPassageSetPart7Handler _handler;

    public CreateToeicPassageSetPart7HandlerTests()
    {
        _handler = new CreateToeicPassageSetPart7Handler(_repo, _knowledgeTopicRepo);
    }

    private static PassagePart7Input MakePassage(int order, string type = "Email")
        => new(order, type, null, $"Passage {order} text.");

    private static QuestionPart7Input MakeQuestion(int order, int answerCount = 4)
        => new(order, $"Q{order} text", null,
            Enumerable.Range(0, answerCount)
                .Select(i => new AnswerPart7Input($"A{i}", i == 0)));

    private static CreateToeicPassageSetPart7Command MakeCommand(
        IEnumerable<PassagePart7Input> passages,
        IEnumerable<QuestionPart7Input> questions,
        int[]? tagIds = null,
        int[]? knowledgeTopicIds = null)
        => new(passages, "Set explanation", tagIds ?? [], knowledgeTopicIds ?? [], questions);

    private static CreateToeicPassageSetPart7Command SingleSet(int questionCount, int[]? tagIds = null, int[]? knowledgeTopicIds = null)
        => MakeCommand([MakePassage(0)], Enumerable.Range(0, questionCount).Select(i => MakeQuestion(i)), tagIds, knowledgeTopicIds);

    private static CreateToeicPassageSetPart7Command DoubleSet(int questionCount)
        => MakeCommand([MakePassage(0), MakePassage(1)], Enumerable.Range(0, questionCount).Select(i => MakeQuestion(i)));

    private static CreateToeicPassageSetPart7Command TripleSet(int questionCount)
        => MakeCommand([MakePassage(0), MakePassage(1), MakePassage(2)], Enumerable.Range(0, questionCount).Select(i => MakeQuestion(i)));

    [Fact]
    public async Task Handle_SingleSet2Questions_ReturnsSuccess()
    {
        var result = await _handler.Handle(SingleSet(2), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _ = _repo.Received(1).AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SingleSet1Question_ReturnsInvalid()
    {
        var result = await _handler.Handle(SingleSet(1), CancellationToken.None);

        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("PassageCount=1 requires 2, 3, or 4 questions"));
        _ = _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SingleSet5Questions_ReturnsInvalid()
    {
        var result = await _handler.Handle(SingleSet(5), CancellationToken.None);

        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("PassageCount=1 requires 2, 3, or 4 questions"));
        _ = _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DoubleSet5Questions_ReturnsSuccess()
    {
        var result = await _handler.Handle(DoubleSet(5), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _ = _repo.Received(1).AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DoubleSet4Questions_ReturnsInvalid()
    {
        var result = await _handler.Handle(DoubleSet(4), CancellationToken.None);

        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("PassageCount=2 or 3 requires exactly 5 questions"));
        _ = _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DoubleSet6Questions_ReturnsInvalid()
    {
        var result = await _handler.Handle(DoubleSet(6), CancellationToken.None);

        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("PassageCount=2 or 3 requires exactly 5 questions"));
        _ = _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TripleSet5Questions_ReturnsSuccess()
    {
        var result = await _handler.Handle(TripleSet(5), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _ = _repo.Received(1).AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TripleSet4Questions_ReturnsInvalid()
    {
        var result = await _handler.Handle(TripleSet(4), CancellationToken.None);

        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("PassageCount=2 or 3 requires exactly 5 questions"));
        _ = _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InvalidPassageType_ReturnsInvalid()
    {
        var command = MakeCommand([MakePassage(0, "NotAType")], Enumerable.Range(0, 2).Select(i => MakeQuestion(i)));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeFalse();
        result.ValidationErrors.ShouldContain(e => e.ErrorMessage.Contains("Unrecognized PassageType"));
        _ = _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ValidCreate_AddsEntityWithCorrectCounts()
    {
        ToeicPassageSetPart7? captured = null;
        _ = _repo.AddAsync(Arg.Do<ToeicPassageSetPart7>(p => captured = p), Arg.Any<CancellationToken>());

        var result = await _handler.Handle(DoubleSet(5), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        captured.ShouldNotBeNull();
        captured!.PassageCount.ShouldBe(2);
        captured.Passages.Count.ShouldBe(2);
        captured.Questions.Count.ShouldBe(5);
        captured.Questions.Sum(q => q.Answers.Count).ShouldBe(5 * 4);
    }

    [Fact]
    public async Task Handle_DuplicateTagIds_AddsOnlyDistinctTags()
    {
        ToeicPassageSetPart7? captured = null;
        _ = _repo.AddAsync(Arg.Do<ToeicPassageSetPart7>(p => captured = p), Arg.Any<CancellationToken>());

        var result = await _handler.Handle(SingleSet(2, [1, 1, 2, 2]), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        captured!.ToeicPart7Tags.Select(t => t.TagId.Value).Distinct().Count().ShouldBe(2);
        captured.ToeicPart7Tags.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Handle_ValidKnowledgeTopicIds_AddsKnowledgeLinks()
    {
        // Arrange
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(1), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic1"));
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(2), Arg.Any<CancellationToken>())
            .Returns(new KnowledgeTopic(KnowledgeTopicId.From(1), "Topic2"));
        ToeicPassageSetPart7? captured = null;
        _ = _repo.AddAsync(Arg.Do<ToeicPassageSetPart7>(p => captured = p), Arg.Any<CancellationToken>());

        var result = await _handler.Handle(SingleSet(2, tagIds: null, knowledgeTopicIds: [1, 2]), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        captured.ShouldNotBeNull();
        captured!.KnowledgeLinks.Count.ShouldBe(2);
        captured.KnowledgeLinks.ShouldContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(1));
        captured.KnowledgeLinks.ShouldContain(l => l.KnowledgeTopicId == KnowledgeTopicId.From(2));
    }

    [Fact]
    public async Task Handle_KnowledgeTopicNotFound_ReturnsInvalid()
    {
        // Arrange
        _knowledgeTopicRepo.GetByIdAsync(KnowledgeTopicId.From(99), Arg.Any<CancellationToken>())
            .Returns((KnowledgeTopic?)null);

        var result = await _handler.Handle(SingleSet(2, tagIds: null, knowledgeTopicIds: [99]), CancellationToken.None);

        // Assert
        result.IsInvalid().ShouldBeTrue();
        await _repo.DidNotReceive().AddAsync(Arg.Any<ToeicPassageSetPart7>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_EmptyKnowledgeTopicIds_NoKnowledgeLinks()
    {
        // Arrange
        ToeicPassageSetPart7? captured = null;
        _ = _repo.AddAsync(Arg.Do<ToeicPassageSetPart7>(p => captured = p), Arg.Any<CancellationToken>());

        var result = await _handler.Handle(SingleSet(2, tagIds: null, knowledgeTopicIds: []), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        captured.ShouldNotBeNull();
        captured!.KnowledgeLinks.Count.ShouldBe(0);
    }
}
