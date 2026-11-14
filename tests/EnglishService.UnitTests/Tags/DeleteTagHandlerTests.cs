using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.DictionaryWordAggregate.Specifications;

namespace EnglishService.UnitTests.Tags;

public class DeleteTagHandlerTests
{
    private readonly IRepository<Tag> _tags = Substitute.For<IRepository<Tag>>();
    private readonly IReadRepository<DictionaryWord> _words = Substitute.For<IReadRepository<DictionaryWord>>();
    private readonly IReadRepository<ToeicItem> _items = Substitute.For<IReadRepository<ToeicItem>>();
    private DeleteTagHandler Handler() => new(_tags, _words, _items);

    [Fact]
    public async Task InUseByDictionaryWord_IsConflict()
    {
        _words.AnyAsync(Arg.Any<DictionaryWordsByTagIdSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        (await Handler().Handle(new DeleteTagCommand(1), default)).IsConflict().ShouldBeTrue();
        await _tags.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task InUseByToeicItem_IsConflict()
    {
        _items.AnyAsync(Arg.Any<ToeicItemsByTagSpec>(), Arg.Any<CancellationToken>()).Returns(true);
        (await Handler().Handle(new DeleteTagCommand(1), default)).IsConflict().ShouldBeTrue();
    }

    [Fact]
    public async Task Force_DeletesWithoutCheckingUse()
    {
        var tag = new Tag("Office");
        _tags.GetByIdAsync(TagId.From(1), Arg.Any<CancellationToken>()).Returns(tag);
        (await Handler().Handle(new DeleteTagCommand(1, Force: true), default)).IsSuccess.ShouldBeTrue();
        await _tags.Received().DeleteAsync(tag, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Missing_IsNotFound() =>
        (await Handler().Handle(new DeleteTagCommand(9), default)).Status.ShouldBe(ResultStatus.NotFound);
}
