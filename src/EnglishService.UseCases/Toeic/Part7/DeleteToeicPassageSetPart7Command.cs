using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part7;

public record DeleteToeicPassageSetPart7Command(int Id) : ICommand<Result>;

public class DeleteToeicPassageSetPart7Handler(
    IRepository<ToeicPassageSetPart7> _repository,
    IToeicHistory _history)
    : ICommandHandler<DeleteToeicPassageSetPart7Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicPassageSetPart7Command command, CancellationToken ct)
    {
        var passageSet = await _repository.GetByIdAsync(ToeicPassageSetPart7Id.From(command.Id), ct);
        if (passageSet is null)
            return Result.NotFound();

        // Session history points at its questions (FK restrict): refuse with 409 instead of failing on the key.
        if (await _history.AnyAnswerAsync<Part7QuizSessionAnswer>(a => a.Question!.ToeicPassageSetPart7Id == passageSet.Id, ct))
            return Result.Conflict(ToeicHistoryErrors.InUse);

        await _repository.DeleteAsync(passageSet, ct);
        return Result.Success();
    }
}
