using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.UseCases.Dictionary.IncrementWordScore;

namespace EnglishService.UnitTests.Dictionary;

public class IncrementWordScoreHandlerTests
{
    private readonly IRepository<DictionaryWord> _mockRepo = Substitute.For<IRepository<DictionaryWord>>();
    private readonly IncrementWordScoreHandler _handler;

    public IncrementWordScoreHandlerTests()
    {
        _handler = new IncrementWordScoreHandler(_mockRepo);
    }

    private static DictionaryWord CreateWordWithId(int id)
    {
        var word = new DictionaryWord($"word{id}", WordType.Noun, null, "nghĩa");
        word.GetType().BaseType!.GetProperty("Id")!.SetValue(word, DictionaryWordId.From(id));
        return word;
    }

    [Fact]
    public async Task Handle_Correct_CallsUpdate()
    {
        // Arrange
        var word = CreateWordWithId(1);
        _mockRepo.GetByIdAsync(DictionaryWordId.From(1), Arg.Any<CancellationToken>())
            .Returns(word);

        var command = new IncrementWordScoreCommand(DictionaryWordId.From(1), IsCorrect: true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _mockRepo.Received(1).UpdateAsync(word, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Wrong_CallsUpdate()
    {
        // Arrange
        var word = CreateWordWithId(1);
        _mockRepo.GetByIdAsync(DictionaryWordId.From(1), Arg.Any<CancellationToken>())
            .Returns(word);

        var command = new IncrementWordScoreCommand(DictionaryWordId.From(1), IsCorrect: false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _mockRepo.Received(1).UpdateAsync(word, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DefaultCommand_CallsUpdate()
    {
        // Arrange
        var word = CreateWordWithId(1);
        _mockRepo.GetByIdAsync(DictionaryWordId.From(1), Arg.Any<CancellationToken>())
            .Returns(word);

        var command = new IncrementWordScoreCommand(DictionaryWordId.From(1));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        await _mockRepo.Received(1).UpdateAsync(word, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_EntityNotFound_ReturnsNotFound()
    {
        // Arrange
        _mockRepo.GetByIdAsync(DictionaryWordId.From(99), Arg.Any<CancellationToken>())
            .Returns((DictionaryWord?)null);

        var command = new IncrementWordScoreCommand(DictionaryWordId.From(99));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsNotFound().ShouldBeTrue();
        await _mockRepo.DidNotReceive().UpdateAsync(Arg.Any<DictionaryWord>(), Arg.Any<CancellationToken>());
    }
}
