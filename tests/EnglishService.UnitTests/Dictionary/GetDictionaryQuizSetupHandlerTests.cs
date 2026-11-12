using EnglishService.UseCases.Dictionary;
using EnglishService.UseCases.Dictionary.GetDictionaryQuizSetup;

namespace EnglishService.UnitTests.Dictionary;

public class GetDictionaryQuizSetupHandlerTests
{
    private readonly IGetDictionaryQuizCandidateWordsQueryService _queryService;
    private readonly ICurrentUserService _currentUserService;
    private readonly GetDictionaryQuizSetupHandler _handler;

    public GetDictionaryQuizSetupHandlerTests()
    {
        _queryService = Substitute.For<IGetDictionaryQuizCandidateWordsQueryService>();
        _currentUserService = Substitute.For<ICurrentUserService>();
        _currentUserService.GetCurrentUserIdAsync(Arg.Any<CancellationToken>()).Returns(UserId.From(1));
        _handler = new GetDictionaryQuizSetupHandler(_queryService, _currentUserService);
    }

    private static FlashcardWordDto Word(int id, int score) =>
        new(id, $"word{id}", "verb", $"/pron/{id}", $"nghia{id}", score);

    private void SetupCandidates(IReadOnlyList<FlashcardWordDto> candidates) =>
        _queryService.GetCandidatesAsync(UserId.From(1), default(int?), default(string?), default(CancellationToken))
            .ReturnsForAnyArgs(candidates);

    [Fact]
    public async Task Handle_SufficientWordsInAllBuckets_ReturnsCorrectCount()
    {
        // Arrange
        var candidates = new List<FlashcardWordDto>();
        candidates.AddRange(Enumerable.Range(1, 5).Select(i => Word(i, 0)));   // Bucket A (score <= 2)
        candidates.AddRange(Enumerable.Range(6, 5).Select(i => Word(i, 3)));   // Bucket B (score 3-4)
        candidates.AddRange(Enumerable.Range(11, 5).Select(i => Word(i, 5)));  // Bucket C (score 5-6)
        candidates.AddRange(Enumerable.Range(16, 5).Select(i => Word(i, 7)));  // Bucket D (score > 6)
        SetupCandidates(candidates);

        var query = new GetDictionaryQuizSetupQuery(Count: 20, TagId: null, WordType: null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(20);
    }

    [Fact]
    public async Task Handle_BucketDShortfall_FillsFromBucketC()
    {
        // Arrange
        var candidates = new List<FlashcardWordDto>();
        candidates.AddRange(Enumerable.Range(1, 5).Select(i => Word(i, 0)));   // Bucket A: 5 words
        candidates.AddRange(Enumerable.Range(6, 5).Select(i => Word(i, 3)));   // Bucket B: 5 words
        candidates.AddRange(Enumerable.Range(11, 10).Select(i => Word(i, 5))); // Bucket C: 10 words (extra for fill)
        candidates.AddRange(Enumerable.Range(21, 2).Select(i => Word(i, 7)));  // Bucket D: 2 words (shortfall)
        SetupCandidates(candidates);

        var query = new GetDictionaryQuizSetupQuery(Count: 20, TagId: null, WordType: null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(20);
    }

    [Fact]
    public async Task Handle_MultipleBucketsShortfall_CascadesFromLowerBuckets()
    {
        // Arrange
        var candidates = new List<FlashcardWordDto>();
        candidates.AddRange(Enumerable.Range(1, 8).Select(i => Word(i, 0)));   // Bucket A: 8 words
        candidates.AddRange(Enumerable.Range(9, 7).Select(i => Word(i, 3)));   // Bucket B: 7 words
        candidates.AddRange(Enumerable.Range(16, 3).Select(i => Word(i, 5)));  // Bucket C: 3 words (shortfall)
        candidates.AddRange(Enumerable.Range(19, 2).Select(i => Word(i, 7)));  // Bucket D: 2 words (shortfall)
        SetupCandidates(candidates);

        var query = new GetDictionaryQuizSetupQuery(Count: 20, TagId: null, WordType: null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(20);
    }

    [Fact]
    public async Task Handle_TotalCandidatesLessThanCount_ReturnsAllAvailable()
    {
        // Arrange
        var candidates = new List<FlashcardWordDto>();
        candidates.AddRange(Enumerable.Range(1, 2).Select(i => Word(i, 0)));   // Bucket A: 2 words
        candidates.AddRange(Enumerable.Range(3, 2).Select(i => Word(i, 3)));   // Bucket B: 2 words
        candidates.AddRange(Enumerable.Range(5, 2).Select(i => Word(i, 5)));   // Bucket C: 2 words
        candidates.AddRange(Enumerable.Range(7, 2).Select(i => Word(i, 7)));   // Bucket D: 2 words
        SetupCandidates(candidates);

        var query = new GetDictionaryQuizSetupQuery(Count: 20, TagId: null, WordType: null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(8);
    }

    [Fact]
    public async Task Handle_CountEqualsFour_OneWordPerBucket()
    {
        // Arrange
        var candidates = new List<FlashcardWordDto>();
        candidates.Add(Word(1, 0));   // Bucket A
        candidates.Add(Word(2, 3));   // Bucket B
        candidates.Add(Word(3, 5));   // Bucket C
        candidates.Add(Word(4, 7));   // Bucket D
        SetupCandidates(candidates);

        var query = new GetDictionaryQuizSetupQuery(Count: 4, TagId: null, WordType: null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(4);
    }

    [Fact]
    public async Task Handle_WithCategoryAndWordType_PassesParametersToService()
    {
        // Arrange
        _queryService.GetCandidatesAsync(UserId.From(1), default(int?), default(string?), default(CancellationToken))
            .ReturnsForAnyArgs((IReadOnlyList<FlashcardWordDto>)Array.Empty<FlashcardWordDto>());

        var query = new GetDictionaryQuizSetupQuery(Count: 10, TagId: 5, WordType: "noun");

        // Act
        _ = await _handler.Handle(query, CancellationToken.None);

        // Assert
        var calls = _queryService.ReceivedCalls().ToList();
        calls.Count.ShouldBe(1);
        ((int?)calls[0].GetArguments()[1]).ShouldBe(5);
        ((string?)calls[0].GetArguments()[2]).ShouldBe("noun");
    }

    [Fact]
    public async Task Handle_ReturnsResult_HasAllExpectedWords()
    {
        // Arrange
        var candidates = new List<FlashcardWordDto>();
        candidates.AddRange(Enumerable.Range(1, 10).Select(i => Word(i, 0)));   // Bucket A
        candidates.AddRange(Enumerable.Range(11, 10).Select(i => Word(i, 3)));  // Bucket B
        candidates.AddRange(Enumerable.Range(21, 10).Select(i => Word(i, 5)));  // Bucket C
        candidates.AddRange(Enumerable.Range(31, 10).Select(i => Word(i, 7)));  // Bucket D
        SetupCandidates(candidates);

        var query = new GetDictionaryQuizSetupQuery(Count: 40, TagId: null, WordType: null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(40);

        var expectedIds = candidates.Select(w => w.Id).OrderBy(id => id).ToList();
        var actualIds = result.Value.Select(w => w.Id).OrderBy(id => id).ToList();
        expectedIds.ShouldBe(actualIds);
    }
}
