using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.DictionaryWordAggregate.Specifications;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.EnglishAggregate.Specifications;

namespace EnglishService.UseCases.Dictionary;

public record ImportWordItem(
    string Word,
    string WordType,
    string? Pronunciation,
    string VietnameseMeaning,
    string? RootWord,
    IReadOnlyList<string> Tags);

public record ImportWordError(
    int Index,
    string Word,
    string WordType,
    string Reason);

public record ImportedWordItem(int Id, string Word, string WordType);

public record ImportDictionaryWordsResult(
    int Imported,
    int Skipped,
    IReadOnlyList<ImportWordError> Errors,
    IReadOnlyList<ImportedWordItem> ImportedWords);

public record ImportDictionaryWordsCommand(
    IReadOnlyList<ImportWordItem> Words,
    bool SkipErrors) : ICommand<Result<ImportDictionaryWordsResult>>;

public class ImportDictionaryWordsHandler(
    IRepository<DictionaryWord> _wordRepo,
    IRepository<Tag> _tagRepo)
    : ICommandHandler<ImportDictionaryWordsCommand, Result<ImportDictionaryWordsResult>>
{
    public async ValueTask<Result<ImportDictionaryWordsResult>> Handle(
        ImportDictionaryWordsCommand command,
        CancellationToken ct)
    {
        var tagCache = await EnsureTagsAsync(command.Words, ct);

        var errors = new List<ImportWordError>();
        var skipped = 0;
        var toInsert = new List<DictionaryWord>();
        var seen = new HashSet<(string Word, string Type)>();

        foreach (var (item, index) in command.Words.Select((w, i) => (w, i)))
        {
            if (!WordType.TryFromName(item.WordType, false, out var wordType))
            {
                errors.Add(new ImportWordError(index, item.Word, item.WordType, "Invalid WordType"));
                if (!command.SkipErrors)
                    return Result.Success(new ImportDictionaryWordsResult(0, 0, errors.AsReadOnly(), Array.Empty<ImportedWordItem>()));
                skipped++;
                continue;
            }

            if (!seen.Add((item.Word, wordType.Name)))
            {
                errors.Add(new ImportWordError(index, item.Word, item.WordType, "Duplicate word in request"));
                if (!command.SkipErrors)
                    return Result.Success(new ImportDictionaryWordsResult(0, 0, errors.AsReadOnly(), Array.Empty<ImportedWordItem>()));
                skipped++;
                continue;
            }

            var duplicate = await _wordRepo.FirstOrDefaultAsync(
                new DictionaryWordByWordAndTypeSpec(item.Word, wordType), ct);
            if (duplicate is not null)
            {
                errors.Add(new ImportWordError(index, item.Word, item.WordType, "Duplicate word"));
                if (!command.SkipErrors)
                    return Result.Success(new ImportDictionaryWordsResult(0, 0, errors.AsReadOnly(), Array.Empty<ImportedWordItem>()));
                skipped++;
                continue;
            }

            DictionaryWordId? rootWordId = null;
            if (!string.IsNullOrWhiteSpace(item.RootWord))
            {
                var rootWord = await _wordRepo.FirstOrDefaultAsync(
                    new DictionaryWordByWordAndTypeSpec(item.RootWord, wordType), ct);
                if (rootWord != null)
                    rootWordId = rootWord.Id;
            }

            var entity = new DictionaryWord(
                item.Word, wordType, item.Pronunciation, item.VietnameseMeaning);

            if (rootWordId.HasValue)
                entity.SetRootWord(rootWordId.Value);

            foreach (var tagName in item.Tags)
            {
                if (tagCache.TryGetValue(tagName, out var tag))
                    entity.AddTag(new DictionaryWordTag(entity.Id, tag.Id));
            }

            toInsert.Add(entity);
        }

        var importedWords = new List<ImportedWordItem>();
        foreach (var entity in toInsert)
        {
            var saved = await _wordRepo.AddAsync(entity, ct);
            importedWords.Add(new ImportedWordItem(saved.Id.Value, saved.Word, saved.WordType.Name));
        }

        return Result.Success(new ImportDictionaryWordsResult(importedWords.Count, skipped, errors.AsReadOnly(), importedWords.AsReadOnly()));
    }

    private async Task<Dictionary<string, Tag>> EnsureTagsAsync(
        IReadOnlyList<ImportWordItem> words,
        CancellationToken ct)
    {
        var allNames = words
            .SelectMany(w => w.Tags)
            .Distinct()
            .ToList();

        var cache = new Dictionary<string, Tag>(StringComparer.OrdinalIgnoreCase);

        foreach (var tagName in allNames)
        {
            var tag = await _tagRepo.FirstOrDefaultAsync(
                new TagByNameSpec(tagName), ct);

            if (tag == null)
            {
                tag = new Tag(tagName);
                tag = await _tagRepo.AddAsync(tag, ct);
            }

            cache[tagName] = tag;
        }

        return cache;
    }
}
