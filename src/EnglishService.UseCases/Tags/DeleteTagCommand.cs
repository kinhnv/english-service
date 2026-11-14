using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.DictionaryWordAggregate.Specifications;
using EnglishService.Core.EnglishAggregate;

using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Tags;

public record DeleteTagCommand(int Id, bool Force = false) : ICommand<Result>;

public class DeleteTagHandler(
  IRepository<Tag> _repository,
  IReadRepository<DictionaryWord> _wordRepository,
  IReadRepository<ToeicItem> _toeicItems)
  : ICommandHandler<DeleteTagCommand, Result>
{
    public async ValueTask<Result> Handle(DeleteTagCommand command, CancellationToken ct)
    {
        var tagId = TagId.From(command.Id);

        if (!command.Force)
        {
            var usedIn = new List<string>();
            if (await _wordRepository.AnyAsync(new DictionaryWordsByTagIdSpec(tagId), ct))
                usedIn.Add("dictionary words");
            if (await _toeicItems.AnyAsync(new ToeicItemsByTagSpec(tagId), ct))
                usedIn.Add("TOEIC questions");
            if (usedIn.Count > 0)
                return Result.Conflict($"Tag is in use by: {string.Join(", ", usedIn)}");
        }

        var tag = await _repository.GetByIdAsync(tagId, ct);
        if (tag is null)
            return Result.NotFound();

        await _repository.DeleteAsync(tag, ct);
        return Result.Success();
    }
}

public class ToeicItemsByTagSpec : Specification<ToeicItem>
{
    public ToeicItemsByTagSpec(TagId tagId) => Query.Where(i => i.Tags.Any(t => t.TagId == tagId));
}
