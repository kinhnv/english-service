using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part6;

public record DeleteToeicPassagePart6Command(int Id) : ICommand<Result>;

public class DeleteToeicPassagePart6Handler(
    IRepository<ToeicPassagePart6> _repository,
    IToeicHistory _history)
    : ICommandHandler<DeleteToeicPassagePart6Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicPassagePart6Command command, CancellationToken ct)
    {
        var passage = await _repository.GetByIdAsync(ToeicPassagePart6Id.From(command.Id), ct);
        if (passage is null)
            return Result.NotFound();

        // Session history points at its questions (FK restrict): refuse with 409 instead of failing on the key.
        if (await _history.AnyAnswerAsync<Part6QuizSessionAnswer>(a => a.Question!.ToeicPassagePart6Id == passage.Id, ct))
            return Result.Conflict(ToeicHistoryErrors.InUse);

        await _repository.DeleteAsync(passage, ct);
        return Result.Success();
    }
}
