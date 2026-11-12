using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part7;

public record DeleteToeicPassageSetPart7Command(int Id) : ICommand<Result>;

public class DeleteToeicPassageSetPart7Handler(
    IRepository<ToeicPassageSetPart7> _repository)
    : ICommandHandler<DeleteToeicPassageSetPart7Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicPassageSetPart7Command command, CancellationToken ct)
    {
        var passageSet = await _repository.GetByIdAsync(ToeicPassageSetPart7Id.From(command.Id), ct);
        if (passageSet is null)
            return Result.NotFound();

        await _repository.DeleteAsync(passageSet, ct);
        return Result.Success();
    }
}
