using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.UseCases.Dictionary.IncrementWordScore;

public record IncrementWordScoreCommand(DictionaryWordId Id, bool IsCorrect = true) : ICommand<Result>;

public class IncrementWordScoreHandler(IRepository<DictionaryWord> _repository)
    : ICommandHandler<IncrementWordScoreCommand, Result>
{
    public async ValueTask<Result> Handle(IncrementWordScoreCommand command, CancellationToken ct)
    {
        var word = await _repository.GetByIdAsync(command.Id, ct);
        if (word is null)
            return Result.NotFound();

        // TODO: T-F15 implements proper upsert via UserDictionaryWordScore
        await _repository.UpdateAsync(word, ct);
        return Result.Success();
    }
}
