using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.DictionaryWordAggregate.Specifications;
using EnglishService.Core.EnglishAggregate;

namespace EnglishService.UseCases.Dictionary;

public record UpdateDictionaryWordCommand(
    DictionaryWordId Id,
    string Word,
    string WordType,
    string? Pronunciation,
    string VietnameseMeaning,
    int? RootWordId,
    IReadOnlyList<int> TagIds) : ICommand<Result>;

public class UpdateDictionaryWordHandler(IRepository<DictionaryWord> _repo)
    : ICommandHandler<UpdateDictionaryWordCommand, Result>
{
    public async ValueTask<Result> Handle(UpdateDictionaryWordCommand command, CancellationToken ct)
    {
        var entity = await _repo.FirstOrDefaultAsync(
            new DictionaryWordWithTagsSpec(command.Id), ct);

        if (entity is null)
            return Result.NotFound();

        entity.Update(command.Word, WordType.FromName(command.WordType, false), command.Pronunciation, command.VietnameseMeaning);
        if (command.RootWordId.HasValue)
        {
            var rootId = DictionaryWordId.From(command.RootWordId.Value);
            if (await RootWordRules.CheckAsync(_repo, entity.Id, rootId, ct) is { } error)
                return Result.Invalid(error);
        }
        entity.SetRootWord(command.RootWordId.HasValue ? DictionaryWordId.From(command.RootWordId.Value) : null);

        entity.ClearTags();
        foreach (var tagId in command.TagIds)
        {
            entity.AddTag(new DictionaryWordTag(entity.Id, TagId.From(tagId)));
        }

        await _repo.UpdateAsync(entity, ct);
        return Result.Success();
    }
}
