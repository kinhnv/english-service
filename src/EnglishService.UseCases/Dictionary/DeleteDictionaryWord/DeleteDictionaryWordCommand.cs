using EnglishService.Core.DictionaryWordAggregate;

namespace EnglishService.UseCases.Dictionary;

public record DeleteDictionaryWordCommand(DictionaryWordId Id) : ICommand<Result>;

public class DeleteDictionaryWordHandler(IRepository<DictionaryWord> _wordRepo)
    : ICommandHandler<DeleteDictionaryWordCommand, Result>
{
    public async ValueTask<Result> Handle(DeleteDictionaryWordCommand command, CancellationToken ct)
    {
        var entity = await _wordRepo.GetByIdAsync(command.Id, ct);
        if (entity is null)
            return Result.NotFound();

        await _wordRepo.DeleteAsync(entity, ct);
        return Result.Success();
    }
}
