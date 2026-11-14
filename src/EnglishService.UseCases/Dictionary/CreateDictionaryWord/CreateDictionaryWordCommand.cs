using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;

namespace EnglishService.UseCases.Dictionary;

public record CreateDictionaryWordCommand(
    string Word,
    string WordType,
    string? Pronunciation,
    string VietnameseMeaning,
    int? RootWordId,
    IReadOnlyList<int> TagIds) : ICommand<Result<DictionaryWordId>>;

public class CreateDictionaryWordHandler(IRepository<DictionaryWord> _wordRepo)
    : ICommandHandler<CreateDictionaryWordCommand, Result<DictionaryWordId>>
{
    public async ValueTask<Result<DictionaryWordId>> Handle(CreateDictionaryWordCommand command, CancellationToken ct)
    {
        var entity = new DictionaryWord(
            command.Word,
            WordType.FromName(command.WordType, false),
            command.Pronunciation,
            command.VietnameseMeaning);

        if (command.RootWordId.HasValue)
        {
            var rootId = DictionaryWordId.From(command.RootWordId.Value);
            if (await RootWordRules.CheckAsync(_wordRepo, null, rootId, ct) is { } error)
                return Result.Invalid(error);
            entity.SetRootWord(rootId);
        }

        foreach (var tagId in command.TagIds)
        {
            entity.AddTag(new DictionaryWordTag(
                entity.Id,
                TagId.From(tagId)));
        }

        var created = await _wordRepo.AddAsync(entity, ct);
        return created.Id;
    }
}
